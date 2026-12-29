namespace KnowledgeIsPower
{
	public class TriviaRevealFlow : global::KnowledgeIsPower.FlowBase
	{
		private static float s_AnswerRevealTimeSeconds = 1f;
		private static float s_PlayerAnswerRevealTimeSeconds = 1.5f;
		private static float s_CorrectAnswerRevealTimeSeconds = 2.75f;
		private static float s_SubDetailsDuration = 1f;
		private static float s_DetailsDuration = 2f;
		public TriviaRevealFlow() { }

		public static global::System.Collections.IEnumerator TriviaRevealFlow_Internal()
		{
			global::Wish.PG.PlayerManager playerManager = global::Wish.Core.Singleton<global::Wish.PG.PlayerManager>.Instance;
			KIPPlayerManager kipPlayerManager = Singleton<KIPPlayerManager>.Instance;
			global::Wish.PG.Clients clients = global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance;
			int currentPlayers = clients.GetCount();
			AvatarManager avatarManager = Singleton<AvatarManager>.Instance;
			QuestionManager questionManager = Singleton<QuestionManager>.Instance;
			QuestionSet questionSet = questionManager.GetQuestionSet(Singleton<RoundManager>.Instance.CurrentRoundType);
			MultiTextTriviaQuestionSet.MultiTextTriviaQuestion question = null;
			if (questionSet != null)
			{
				QuestionSet.Question currentQuestion;
				questionSet.GetCurrentQuestion(out currentQuestion); // KIP-VERIFY: original read m_CurrentQuestion directly (protected field, inlined accessor)
				question = currentQuestion as MultiTextTriviaQuestionSet.MultiTextTriviaQuestion;
			}
			GameAudioManager gameAudioManager = Singleton<GameAudioManager>.Instance;
			PowerPlayManager powerPlayManager = Singleton<PowerPlayManager>.Instance;
			CommentaryManager commentaryManager = Singleton<CommentaryManager>.Instance;
			CameraManager cameraManager = Singleton<CameraManager>.Instance;
			global::UnityEngine.GameObject triviaRoot = Singleton<SceneManager>.Instance.GetSceneRoot(SceneLoad.Trivia);
			cameraManager.SwitchCamera(CameraType.TriviaTopDown);
			global::UnityEngine.Camera topDownCamera = cameraManager.CurrentCamera.Camera; // KIP-VERIFY: CurrentCamera/Camera accessors inlined (backing field + m_camera)
			PictureQuestionAsset pqa = global::Wish.Core.ComponentLookup.FindChildComponentRecursive<PictureQuestionAsset>(triviaRoot);
			pqa.TurnOffPictureAsset(false);
			yield return global::CoroutineManager.FireCoroutine<TriviaRevealFlow>(SetupAnswerBoardPathfinding(currentPlayers), global::CoroutineManager.GameState.kIngame);
			TriviaAnswerDisplayManager.TurnOnAnswers();
			for (int i = 0; i < currentPlayers; i++)
			{
				AvatarController avatarController = avatarManager.GetAvatarController(kipPlayerManager.GetAvatarIDForPlayer(clients.GetNthClient(i).UID)); // KIP-VERIFY: original called private AvatarManager.GetAvatar and read m_Controller (inlined GetAvatarController)
				avatarController.WipeAwayPowerplays();
			}
			gameAudioManager.PlayAudio("music_trivia_state_05"); // KIP-VERIFY: original called m_AudioManager.PlayAudio directly (inlined GameAudioManager.PlayAudio)
			yield return Singleton<global::WishWait>.Instance.WaitForSeconds(s_AnswerRevealTimeSeconds);
			Singleton<PowerPlayResourceManager>.Instance.ResolvePowerPlayDisplay(PowerPlay.PowerType.kBomb);
			Singleton<PowerPlayResourceManager>.Instance.ResolvePowerPlayDisplay(PowerPlay.PowerType.kFreeze);
			Singleton<PowerPlayResourceManager>.Instance.ResolvePowerPlayDisplay(PowerPlay.PowerType.kOverload);
			Singleton<PowerPlayResourceManager>.Instance.ResolvePowerPlayDisplay(PowerPlay.PowerType.kPaint);
			Singleton<PowerPlayResourceManager>.Instance.ResolvePowerPlayDisplay(PowerPlay.PowerType.kMask);
			Singleton<PowerPlayResourceManager>.Instance.ResolvePowerPlayDisplay(PowerPlay.PowerType.kFreeze_Bomb);
			Singleton<PowerPlayResourceManager>.Instance.ResolvePowerPlayDisplay(PowerPlay.PowerType.kGloop_Nibblers);
			Singleton<PowerPlayResourceManager>.Instance.ResolvePowerPlayDisplay(PowerPlay.PowerType.kGloop_Freeze);
			global::UnityEngine.Transform pathF = Singleton<global::PathManager>.Instance.transform;
			if (pathF != null)
			{
				pathF.localPosition = new global::UnityEngine.Vector3((currentPlayers & 1) == 0 ? 0f : 0.5f, 0f, 0f);
			}
			yield return global::CoroutineManager.FireCoroutine<TriviaRevealFlow>(Singleton<global::PathManager>.Instance.TraversePaths(false), global::CoroutineManager.GameState.kIngame);
			commentaryManager.SetNextCommentaryPhaseAndStartComment(CommentaryManager.CommentPhase.PreAnswers); // KIP-VERIFY: original called SetNextSpeechCommentaryPhase then SelectAndPlayComment if Enabled (inlined wrapper)
			yield return Singleton<global::WishWait>.Instance.WaitForSeconds(s_PlayerAnswerRevealTimeSeconds);
			yield return global::CoroutineManager.FireCoroutine<TriviaRevealFlow>(FlowBase.WaitForSpeechToFinishOrTimeout(), global::CoroutineManager.GameState.kIngame);
			Singleton<PlayerPipManager>.Instance.ToggleAllPiPs(false);
			gameAudioManager.PlayAudio("music_trivia_state_06"); // KIP-VERIFY: original called m_AudioManager.PlayAudio directly (inlined GameAudioManager.PlayAudio)
			for (int i = 0; i < currentPlayers; i++)
			{
				string uid = clients.GetNthClient(i).UID;
				_ = Singleton<KIPPlayerManager>.Instance; // KIP-VERIFY: original fetched KIPPlayerManager.Instance here and discarded it
				int bombsDetonated = 0;
				KIPClient kipClient = Clients_KIPExtensionMethods.GetKIPClient(global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance, uid);
				if (kipClient != null)
				{
					bombsDetonated = kipClient.NumberOfBombsDetonated;
				}
				bool paintCleared = Singleton<KIPPlayerManager>.Instance.GetPaintCleared(uid);
				bool iceCleared = Singleton<KIPPlayerManager>.Instance.GetIceCleared(uid);
				global::TrophyTracker.TriggerTrophyActions(global::TrophyTracker.TrophyAction.No_Bombs, bombsDetonated);
				if (paintCleared)
				{
					global::TrophyTracker.TriggerTrophyActions(global::TrophyTracker.TrophyAction.All_Paint_Removed, 1);
				}
				if (iceCleared)
				{
					global::TrophyTracker.TriggerTrophyActions(global::TrophyTracker.TrophyAction.All_Ice_Removed, 1);
				}
			}
			global::CoroutineManager.FireCoroutine<TriviaRevealFlow>(TriviaAnswerDisplayManager.HighlightCorrectAnswers(), global::CoroutineManager.GameState.kIngame);
			yield return Singleton<global::WishWait>.Instance.WaitForSeconds(0.85f);
			for (int i = 0; i < currentPlayers; i++)
			{
				string uid = clients.GetNthClient(i).UID;
				int answerScore = kipPlayerManager.GetScoreForPlayer(uid, KIPClient.Score.ScoreType.kAnswerScore);
				AvatarController avatarController = avatarManager.GetAvatarController(kipPlayerManager.GetAvatarIDForPlayer(uid)); // KIP-VERIFY: original called private AvatarManager.GetAvatar and read m_Controller (inlined GetAvatarController)
				if (answerScore < 1)
				{
					avatarController.LoseState = (AvatarController.AvatarWinLoseState)(-1);
				}
				else
				{
					avatarController.WinState = (AvatarController.AvatarWinLoseState)(-1);
				}
			}
			yield return Singleton<global::WishWait>.Instance.WaitForSeconds(0.85f);
			commentaryManager.SetNextCommentaryPhaseAndStartComment(CommentaryManager.CommentPhase.AnswerReveal); // KIP-VERIFY: original called SetNextSpeechCommentaryPhase then SelectAndPlayComment if Enabled (inlined wrapper)
			global::System.Collections.Generic.List<string> wrongAnswers = new global::System.Collections.Generic.List<string>();
			global::System.Collections.Generic.List<string> correctAnswers = new global::System.Collections.Generic.List<string>();
			string fastestAnswerUID = string.Empty;
			float fastestAnswerFloat = -1f;
			global::System.Collections.Generic.List<string> flashPointsPlayed = new global::System.Collections.Generic.List<string>();
			int powerPlayID = 0;
			global::System.Collections.Generic.List<string> targetPlayerUIDs = null;
			for (int i = 0; i < currentPlayers; i++)
			{
				string uid = clients.GetNthClient(i).UID;
				int answerScore = kipPlayerManager.GetScoreForPlayer(uid, KIPClient.Score.ScoreType.kAnswerScore);
				global::Wish.PG.Player player = playerManager.GetPlayer(uid);
				if (player != null)
				{
					int answerValue = player.AnswerValue;
					if (answerScore == 0 && answerValue >= 0)
					{
						wrongAnswers.Add(uid);
					}
					if (answerScore > 0 && answerValue >= 0)
					{
						correctAnswers.Add(uid);
					}
				}
				KIPClient answerClient = Clients_KIPExtensionMethods.GetKIPClient(global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance, uid);
				float answerTime = -1f;
				if (answerClient != null)
				{
					answerTime = answerClient.AnswerTime;
				}
				if (answerTime < fastestAnswerFloat || fastestAnswerFloat < 0f)
				{
					fastestAnswerUID = uid;
					fastestAnswerFloat = answerTime;
				}
				playerManager.GetPlayerSlotIndex(uid);
				Singleton<KIPPlayerManager>.Instance.GetQuestionPowerPlayForPlayer(uid, out powerPlayID, out targetPlayerUIDs);
				PowerPlay power = powerPlayManager.GetPowerByID(powerPlayID);
				if (power != null && power.m_Type == PowerPlay.PowerType.kFlashpoints)
				{
					flashPointsPlayed.Add(uid);
				}
			}
			int incorrectAnswers = currentPlayers - correctAnswers.Count;
			global::TrophyUtils.IncorrectTriviaQuestions = incorrectAnswers + global::TrophyUtils.IncorrectTriviaQuestions;
			if (Singleton<RoundManager>.Instance.IsLastTriviaRound())
			{
				if (Singleton<RoundManager>.Instance.LastIterationOfRound()) // KIP-VERIFY: original inlined LastIterationOfRound (m_Rounds[m_CurrentRoundIndex] iteration count - 1 == m_CurrentIterationOfCurrentRound)
				{
					global::TrophyTracker.TriggerTrophyActions(global::TrophyTracker.TrophyAction.Questions_Incorrect, global::TrophyUtils.IncorrectTriviaQuestions);
				}
			}
			if (wrongAnswers.Count + correctAnswers.Count == currentPlayers)
			{
				global::TrophyTracker.TriggerTrophyActions(global::TrophyTracker.TrophyAction.Wrong_Answer, wrongAnswers.Count);
			}
			if (global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance.GetCount() != 0)
			{
				if (wrongAnswers.Count == global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance.GetCount())
				{
					string firstUid = clients.GetNthClient(0).UID;
					global::Wish.PG.Player firstPlayer = global::Wish.Core.Singleton<global::Wish.PG.PlayerManager>.Instance.GetPlayer(firstUid);
					int firstAnswer = -2;
					if (firstPlayer != null)
					{
						firstAnswer = firstPlayer.AnswerValue;
					}
					bool allSameIncorrect = true;
					for (int i = 1; i < global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance.GetCount(); i++)
					{
						string otherUid = clients.GetNthClient(i).UID;
						global::Wish.PG.Player otherPlayer = global::Wish.Core.Singleton<global::Wish.PG.PlayerManager>.Instance.GetPlayer(otherUid);
						if (otherPlayer == null || otherPlayer.AnswerValue != firstAnswer || otherPlayer.AnswerValue < 0)
						{
							allSameIncorrect = false;
							break;
						}
					}
					if (allSameIncorrect)
					{
						global::TrophyTracker.TriggerTrophyActions(global::TrophyTracker.TrophyAction.All_Same_Incorrect, 1);
					}
				}
			}
			if (wrongAnswers.Count == 1)
			{
				if (wrongAnswers[0] == fastestAnswerUID)
				{
					global::TrophyTracker.TriggerTrophyActions(global::TrophyTracker.TrophyAction.First_But_Wrong_Alone, 1);
				}
				if (flashPointsPlayed.Count > 0 && wrongAnswers.Count + correctAnswers.Count == currentPlayers)
				{
					global::TrophyTracker.TriggerTrophyActions(global::TrophyTracker.TrophyAction.Incorrect_On_X2_Alone, 1);
				}
				if (wrongAnswers.Contains(global::TrophyUtils.LastVetoPlayerID))
				{
					if (flashPointsPlayed.Contains(global::TrophyUtils.LastVetoPlayerID))
					{
						global::TrophyTracker.TriggerTrophyActions(global::TrophyTracker.TrophyAction.Veto_X2_Wrong, 1);
					}
				}
			}
			if (global::TrophyUtils.EligiblePlayersFor_Correct_On_PFB.Contains(fastestAnswerUID) && !wrongAnswers.Contains(fastestAnswerUID) && correctAnswers.Contains(fastestAnswerUID))
			{
				global::TrophyTracker.TriggerTrophyActions(global::TrophyTracker.TrophyAction.Correct_On_PFB, 1);
			}
			if (global::TrophyUtils.EligiblePlayersFor_Win_On_DoubleConceal.Contains(fastestAnswerUID) && !wrongAnswers.Contains(fastestAnswerUID) && correctAnswers.Contains(fastestAnswerUID))
			{
				global::TrophyTracker.TriggerTrophyActions(global::TrophyTracker.TrophyAction.Win_Double_Conceal, 1);
			}
			yield return global::CoroutineManager.FireCoroutine<TriviaRevealFlow>(Singleton<global::PathManager>.Instance.TraversePaths(true), global::CoroutineManager.GameState.kIngame);
			yield return global::CoroutineManager.FireCoroutine<TriviaRevealFlow>(SetupAnswerBoardPathfindingForIncorrect(currentPlayers), global::CoroutineManager.GameState.kIngame);
			yield return Singleton<global::WishWait>.Instance.WaitForSeconds(s_CorrectAnswerRevealTimeSeconds);
			FlowBase.s_QuestionBar.HideQuestionBar();
			yield return Singleton<global::WishWait>.Instance.WaitForSeconds(1.5f);
			yield return global::CoroutineManager.FireCoroutine<TriviaRevealFlow>(FlowBase.WaitForSpeechToFinishOrTimeout(), global::CoroutineManager.GameState.kIngame);
			TriviaAnswerDisplayManager.TurnOffAnswers();
			yield return global::CoroutineManager.FireCoroutine<TriviaRevealFlow>(ScoringUI(topDownCamera), global::CoroutineManager.GameState.kIngame);
			yield return global::CoroutineManager.FireCoroutine<TriviaRevealFlow>(FlowBase.WaitForSpeechToFinishOrTimeout(), global::CoroutineManager.GameState.kIngame);
			for (int i = 0; i < currentPlayers; i++)
			{
				AvatarController avatarController = avatarManager.GetAvatarController(kipPlayerManager.GetAvatarIDForPlayer(clients.GetNthClient(i).UID)); // KIP-VERIFY: original called private AvatarManager.GetAvatar and read m_Controller (inlined GetAvatarController)
				avatarController.IdleState = AvatarController.AvatarIdleState.Passive;
			}
		}

		private static global::System.Collections.IEnumerator SetupAnswerBoardPathfinding(int currentPlayers)
		{
			global::Wish.PG.PlayerManager playerManager = global::Wish.Core.Singleton<global::Wish.PG.PlayerManager>.Instance;
			AvatarManager avatarManager = Singleton<AvatarManager>.Instance;
			global::PathManager pathManager = Singleton<global::PathManager>.Instance;
			pathManager.ClearPaths();
			int slotID = -1;
			int answerID = -1;
			int answerCount = currentPlayers;
			float answerTime = 0f;
			global::Hex startHex = null;
			global::Hex endHex = null;
			global::PathManager.Path path = null;
			int correctAnswerID = TriviaScoringCalculation.GetCorrectAnswerIndex();
			for (int i = 0; i < currentPlayers; i++)
			{
				global::Wish.PG.Client client = global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance.GetNthClient(i);
				global::Wish.PG.Player player = playerManager.GetPlayer(client.UID);
				answerID = -2;
				if (player != null)
				{
					answerID = player.AnswerValue;
				}
				slotID = -1;
				if (client.player != null && client.player.PlayerSlot != null)
				{
					slotID = client.player.PlayerSlot.SlotIndex;
				}
				_ = Singleton<KIPPlayerManager>.Instance; // KIP-VERIFY: original fetched KIPPlayerManager.Instance here and discarded it
				KIPClient kipClient = Clients_KIPExtensionMethods.GetKIPClient(global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance, client.UID);
				answerTime = -1f;
				if (kipClient != null)
				{
					answerTime = kipClient.AnswerTime;
				}
				Singleton<KIPPlayerManager>.Instance.GetPositionForAnswerTime(answerTime, (float)correctAnswerID);
				string avatarID = Singleton<KIPPlayerManager>.Instance.GetAvatarIDForPlayer(client.UID);
				path = pathManager.AddPath(avatarID);
				startHex = pathManager.FindHexPosition(0, currentPlayers, slotID);
				endHex = pathManager.FindHexPosition(global::KnowledgeIsPower.SimpleSingleton<global::RandomQuestionDisplay>.Instance.GetDisplayIndex(answerID) + 1, answerCount, slotID);
				AvatarController avatarController = avatarManager.GetAvatarController(avatarID); // KIP-VERIFY: original called private AvatarManager.GetAvatar and read m_Controller (inlined GetAvatarController)
				if (endHex == null)
				{
					if ((uint)global::KnowledgeIsPower.SimpleSingleton<global::RandomQuestionDisplay>.Instance.GetDisplayIndex(correctAnswerID) < 2u)
					{
						endHex = Singleton<global::PathManager>.Instance.GetSinBinNodes[i];
						path.Init(startHex, endHex, avatarController.transform, pathManager.GetOffsetX(), pathManager.GetOffsetZ(), slotID, 0f, true);
						path.AnswerTime = answerTime;
						path.hold = true;
					}
					else
					{
						pathManager.SetAgentStationary(startHex, pathManager.m_Paths.Count - 1, avatarController.transform);
					}
				}
				else
				{
					float answerDuration = Singleton<RoundManager>.Instance.GetRoundAnswerTime(); // KIP-VERIFY: original inlined GetCurrentRound().m_AnswerDuration (0 if no round)
					path.Init(startHex, endHex, avatarController.transform, pathManager.GetOffsetX(), pathManager.GetOffsetZ(), slotID, answerTime / answerDuration, true);
					path.AnswerTime = answerTime;
				}
			}
			pathManager.SetPaths();
			pathManager.m_Paths.Sort((global::PathManager.Path path1, global::PathManager.Path path2) => path1.AnswerTime.CompareTo(path2.AnswerTime));
			yield return global::CoroutineManager.FireCoroutine<AvatarManager>(pathManager.CalculatePaths(false, -1), global::CoroutineManager.GameState.kIngame);
		}

		private static global::System.Collections.IEnumerator SetupAnswerBoardPathfindingForIncorrect(int currentPlayers)
		{
			global::Wish.PG.PlayerManager playerManager = global::Wish.Core.Singleton<global::Wish.PG.PlayerManager>.Instance;
			AvatarManager avatarManager = Singleton<AvatarManager>.Instance;
			global::PathManager pathManager = Singleton<global::PathManager>.Instance;
			pathManager.ClearPaths();
			int slotID = -1;
			int answerID = -1;
			int correctAnswerID = TriviaScoringCalculation.GetCorrectAnswerIndex();
			int answerCount = currentPlayers;
			global::Hex endHex = null;
			global::PathManager.Path path = null;
			float answerTime = 0f;
			global::Hex startHex = null;
			Singleton<global::PathManager>.Instance.SetStationaryTestNodes(); // KIP-VERIFY: original inlined the avoidanceHexes Grid.GetNode/DeleteNode loop (private m_Grid)
			bool allIncorrect = true;
			if (currentPlayers > 0)
			{
				for (int i = 0; i < currentPlayers; i++)
				{
					global::Wish.PG.Client client = global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance.GetNthClient(i);
					global::Wish.PG.Player player = playerManager.GetPlayer(client.UID);
					answerID = -2;
					if (player != null)
					{
						answerID = player.AnswerValue;
					}
					if (answerID == correctAnswerID)
					{
						allIncorrect = false;
						break;
					}
				}
				for (int i = 0; i < currentPlayers; i++)
				{
					global::Wish.PG.Client client = global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance.GetNthClient(i);
					slotID = -1;
					if (client.player != null && client.player.PlayerSlot != null)
					{
						slotID = client.player.PlayerSlot.SlotIndex;
					}
					global::Wish.PG.Player player = playerManager.GetPlayer(client.UID);
					bool useCorrectAnswerRegion;
					if (player == null)
					{
						answerID = -2;
						answerTime = (float)i;
						useCorrectAnswerRegion = true;
					}
					else
					{
						answerID = player.AnswerValue;
						answerTime = (float)i;
						useCorrectAnswerRegion = answerID < 0;
					}
					if (useCorrectAnswerRegion)
					{
						if ((uint)global::KnowledgeIsPower.SimpleSingleton<global::RandomQuestionDisplay>.Instance.GetDisplayIndex(correctAnswerID) > 1u)
						{
							startHex = pathManager.FindHexPosition(0, currentPlayers, slotID);
						}
						else
						{
							startHex = Singleton<global::PathManager>.Instance.GetSinBinNodes[i];
						}
					}
					else
					{
						startHex = pathManager.FindHexPosition(global::KnowledgeIsPower.SimpleSingleton<global::RandomQuestionDisplay>.Instance.GetDisplayIndex(answerID) + 1, answerCount, slotID);
					}
					string avatarID = Singleton<KIPPlayerManager>.Instance.GetAvatarIDForPlayer(client.UID);
					path = pathManager.AddPath(avatarID);
					endHex = pathManager.FindHexPosition(global::KnowledgeIsPower.SimpleSingleton<global::RandomQuestionDisplay>.Instance.GetDisplayIndex(correctAnswerID) + 1, answerCount, slotID);
					AvatarController avatarController = avatarManager.GetAvatarController(avatarID); // KIP-VERIFY: original called private AvatarManager.GetAvatar and read m_Controller (inlined GetAvatarController)
					bool initFromStart = false;
					if (!allIncorrect)
					{
						if (answerID == correctAnswerID)
						{
							pathManager.SetAgentStationary(startHex, pathManager.m_Paths.Count - 1, avatarController.transform);
							path.IgnoreAnimation = true;
						}
						else if (endHex == null)
						{
							pathManager.SetAgentStationary(startHex, pathManager.m_Paths.Count - 1, avatarController.transform);
						}
						else if (HasPowerPlay(client.UID))
						{
							path.Init(startHex, endHex, avatarController.transform, pathManager.GetOffsetX(), pathManager.GetOffsetZ(), slotID, 0f, true);
							path.AnswerTime = answerTime;
						}
						else
						{
							initFromStart = true;
						}
					}
					else
					{
						initFromStart = true;
					}
					if (initFromStart)
					{
						path.Init(startHex, startHex, avatarController.transform, pathManager.GetOffsetX(), pathManager.GetOffsetZ(), slotID, 0f, true);
						path.AnswerTime = answerTime;
					}
				}
			}
			pathManager.SetPaths();
			pathManager.m_Paths.Sort((global::PathManager.Path path1, global::PathManager.Path path2) => path1.AnswerTime.CompareTo(path2.AnswerTime));
			yield return global::CoroutineManager.FireCoroutine<AvatarManager>(pathManager.CalculatePaths(true, global::KnowledgeIsPower.SimpleSingleton<global::RandomQuestionDisplay>.Instance.GetDisplayIndex(correctAnswerID) + 1), global::CoroutineManager.GameState.kIngame);
		}

		private static bool HasPowerPlay(string uid)
		{
			int powerPlayID = 0;
			global::System.Collections.Generic.List<string> targetPlayerUIDs = null;
			_ = global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance; // KIP-VERIFY: original fetched Clients.Instance here and discarded it
			Singleton<KIPPlayerManager>.Instance.GetQuestionPowerPlayForPlayer(uid, out powerPlayID, out targetPlayerUIDs);
			PowerPlay power = Singleton<PowerPlayManager>.Instance.GetPowerByID(powerPlayID);
			if (power != null)
			{
				if (power.m_Type == PowerPlay.PowerType.kBet || power.m_Type == PowerPlay.PowerType.kFlashpoints)
				{
					return true;
				}
			}
			return false;
		}

		private static global::System.Collections.IEnumerator AwardMultiplierScores(int currentPlayers, global::Wish.PG.PlayerManager playerManager, PowerPlayManager powerPlayManager, GameAudioManager gameAudioManager, global::UnityEngine.Camera worldSpaceCamera)
		{
			int iteration = 1;
			yield return global::CoroutineManager.FireCoroutine<TriviaRevealFlow>(BalloonPhase(iteration, worldSpaceCamera), global::CoroutineManager.GameState.kIngame);
			yield return global::CoroutineManager.FireCoroutine<TriviaRevealFlow>(Singleton<global::PathManager>.Instance.TraversePaths(true), global::CoroutineManager.GameState.kIngame);
			global::HutongGames.PlayMaker.FsmEventTarget eventTarget = new global::HutongGames.PlayMaker.FsmEventTarget();
			eventTarget.target = global::HutongGames.PlayMaker.FsmEventTarget.EventTarget.Self;
			global::TriviaLightRig triviaLightRig = TriviaAnswerDisplayManager.GetCurrentTriviaLightRig();
			global::UnityEngine.GameObject discoBall = global::UnityEngine.GameObject.Find("ScoreAssets/DiscoballCenterNode");
			CurrentFlashPointsIteration = 0;
			for (int i = 0; i < currentPlayers; i++)
			{
				string playerID = global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance.GetNthClient(i).UID;
				int slot = playerManager.GetPlayerSlotIndex(playerID);
				int powerPlayID;
				global::System.Collections.Generic.List<string> targetPlayerUIDs;
				Singleton<KIPPlayerManager>.Instance.GetQuestionPowerPlayForPlayer(playerID, out powerPlayID, out targetPlayerUIDs);
				PowerPlay power = powerPlayManager.GetPowerByID(powerPlayID);
				if (power != null && power.m_Type == PowerPlay.PowerType.kFlashpoints)
				{
					CurrentFlashPointsIteration = CurrentFlashPointsIteration + 1;
					CurrentFlashPointsPlayer = playerID;
					iteration++;
					global::UnityEngine.GameObject powerPlayAsset = Singleton<PowerPlayResourceManager>.Instance.RetrievePowerPlayAsset(PowerPlay.PowerType.kFlashpoints, slot, false);
					global::PlayMakerFSM balloonFSM = null;
					CommentaryManager commentaryManager = Singleton<CommentaryManager>.Instance;
					commentaryManager.SetNextCommentaryPhaseAndStartComment(CommentaryManager.CommentPhase.AnswerResultFlashpoints); // KIP-VERIFY: original called SetNextSpeechCommentaryPhase then SelectAndPlayComment if Enabled (inlined wrapper)
					if (powerPlayAsset != null)
					{
						balloonFSM = powerPlayAsset.GetComponent<global::PlayMakerFSM>();
						PowerPlayResolution resolution = powerPlayAsset.GetComponent<PowerPlayResolution>();
						if (balloonFSM != null && resolution != null)
						{
							resolution.StopTracking(); // KIP-VERIFY: original wrote m_TrackObject = null, m_TrackPosition = false, m_TrackRotation = false directly
							gameAudioManager.PlayAudio("ui_powerplay_discoball_play", 0f);
							if (discoBall != null)
							{
								balloonFSM.Fsm.Event(eventTarget, "1");
								yield return global::CoroutineManager.FireCoroutine<TriviaRevealFlow>(global::TransformExtensions.Move(powerPlayAsset.transform, discoBall.transform.position, 0.5f, true), global::CoroutineManager.GameState.kIngame);
							}
							yield return Singleton<global::WishWait>.Instance.WaitForSeconds(0.5f);
						}
					}
					yield return global::CoroutineManager.FireCoroutine<TriviaRevealFlow>(BalloonPhase(iteration, worldSpaceCamera), global::CoroutineManager.GameState.kIngame);
					if (balloonFSM != null)
					{
						balloonFSM.Fsm.Event(eventTarget, "2");
						yield return Singleton<global::WishWait>.Instance.WaitForSeconds(0.9f);
					}
					yield return global::CoroutineManager.FireCoroutine<TriviaRevealFlow>(FlowBase.WaitForSpeechToFinishOrTimeout(), global::CoroutineManager.GameState.kIngame);
				}
			}
		}

		private static global::System.Collections.IEnumerator AwardBetScores(int correctAnswerIndex, int currentPlayers, global::Wish.PG.PlayerManager playerManager, PowerPlayManager powerPlayManager, GameAudioManager gameAudioManager, global::UnityEngine.Camera worldSpaceCamera, AvatarManager avatarManager, KIPPlayerManager kipPlayerManager)
		{
			CurrentBetIteration = 0;
			for (int i = 0; i < currentPlayers; i++)
			{
				string playerID = global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance.GetNthClient(i).UID;
				int slot = playerManager.GetPlayerSlotIndex(playerID);
				int powerPlayID;
				global::System.Collections.Generic.List<string> targetPlayerUIDs;
				kipPlayerManager.GetQuestionPowerPlayForPlayer(playerID, out powerPlayID, out targetPlayerUIDs);
				PowerPlay power = powerPlayManager.GetPowerByID(powerPlayID);
				global::HutongGames.PlayMaker.FsmEventTarget eventTarget = new global::HutongGames.PlayMaker.FsmEventTarget();
				eventTarget.target = global::HutongGames.PlayMaker.FsmEventTarget.EventTarget.Self;
				if (power != null && power.m_Type == PowerPlay.PowerType.kBet)
				{
					CurrentBetIteration = CurrentBetIteration + 1;
					CurrentBetPlayer = playerID;
					global::UnityEngine.GameObject powerPlayballoon = Singleton<PowerPlayResourceManager>.Instance.RetrievePowerPlayAsset(PowerPlay.PowerType.kBet, slot, false);
					if (powerPlayballoon != null)
					{
						global::PlayMakerFSM balloonFSM = powerPlayballoon.GetComponent<global::PlayMakerFSM>();
						if (balloonFSM != null)
						{
							float duration = 0.5f;
							for (int j = 0; j < power.m_NumberOfTargets && j < targetPlayerUIDs.Count; j++)
							{
								AddTargetProfilePictureToBalloon(kipPlayerManager, avatarManager, targetPlayerUIDs[j], powerPlayballoon.transform);
								balloonFSM.Fsm.Event(eventTarget, "2");
								Singleton<GameAudioManager>.Instance.PlayAudio("ui_score_bet_reveal_play", 0f);
								yield return Singleton<global::WishWait>.Instance.WaitForSeconds(1.6f);
								string avatarID = kipPlayerManager.GetAvatarIDForPlayer(playerID);
								AvatarController avatarController = avatarManager.GetAvatarController(avatarID); // KIP-VERIFY: original called private AvatarManager.GetAvatar and read m_Controller (inlined GetAvatarController)
								global::Wish.PG.Player targetPlayer = playerManager.GetPlayer(targetPlayerUIDs[j]);
								int targetAnswer = -2;
								if (targetPlayer != null)
								{
									targetAnswer = targetPlayer.AnswerValue;
								}
								if (correctAnswerIndex == targetAnswer)
								{
									avatarController.WinState = (AvatarController.AvatarWinLoseState)(-1);
									Singleton<CommentaryManager>.Instance.SetNextCommentaryPhaseAndStartComment(CommentaryManager.CommentPhase.AnswerResultBetSuccess); // KIP-VERIFY: original called SetNextSpeechCommentaryPhase then SelectAndPlayComment if Enabled (inlined wrapper)
									int currentBetScore = kipPlayerManager.GetScoreForPlayer(targetPlayerUIDs[j], KIPClient.Score.ScoreType.kAnswerScore);
									int totalBonusScore = kipPlayerManager.GetScoreForPlayer(playerID, KIPClient.Score.ScoreType.kBetScore) + currentBetScore;
									kipPlayerManager.AwardScore(playerID, totalBonusScore, KIPClient.Score.ScoreType.kBetScore);
									string betAvatarID = kipPlayerManager.GetAvatarIDForPlayer(targetPlayerUIDs[j]);
									AvatarController betAvatarController = avatarManager.GetAvatarController(betAvatarID); // KIP-VERIFY: original called private AvatarManager.GetAvatar and read m_Controller (inlined GetAvatarController)
									betAvatarController.IdleState = AvatarController.AvatarIdleState.Clap;
									yield return Singleton<global::WishWait>.Instance.WaitForSeconds(1f);
									Singleton<GameAudioManager>.Instance.PlayAudio("ui_score_balloon_pop_play", 0.25f);
									int playerGameScore = kipPlayerManager.GetScoreForPlayer(playerID, KIPClient.Score.ScoreType.kGameScore);
									kipPlayerManager.AwardScore(playerID, playerGameScore + currentBetScore, KIPClient.Score.ScoreType.kGameScore);
									if (kipPlayerManager.GetScoreForPlayer(playerID, KIPClient.Score.ScoreType.kAnswerScore) == 0)
									{
										if (kipPlayerManager.GetPositionForScore(currentBetScore, KIPClient.Score.ScoreType.kAnswerScore) == 1)
										{
											global::TrophyTracker.TriggerTrophyActions(global::TrophyTracker.TrophyAction.Wrong_On_Bet, 1);
										}
									}
									betAvatarController.IdleState = AvatarController.AvatarIdleState.Passive;
									balloonFSM.Fsm.Event(eventTarget, "CORRECT");
									global::UnityEngine.GameObject powerPlayRoot = global::Wish.Core.Util.RecursiveFindChildTransform(powerPlayballoon, "Bet_Root", false);
									Singleton<PlayerPipManager>.Instance.TurnOnPopScoreDetails(playerID, currentBetScore, duration, powerPlayRoot.transform.position, worldSpaceCamera);
								}
								else
								{
									Singleton<GameAudioManager>.Instance.PlayAudio("ui_score_balloon_pop_play", 0.25f);
									avatarController.LoseState = (AvatarController.AvatarWinLoseState)(-1);
									Singleton<CommentaryManager>.Instance.SetNextCommentaryPhaseAndStartComment(CommentaryManager.CommentPhase.AnswerResultBetFail); // KIP-VERIFY: original called SetNextSpeechCommentaryPhase then SelectAndPlayComment if Enabled (inlined wrapper)
									balloonFSM.Fsm.Event(eventTarget, "WRONG");
								}
								yield return Singleton<global::WishWait>.Instance.WaitForSeconds(duration);
								yield return global::CoroutineManager.FireCoroutine<TriviaRevealFlow>(BetSparkles(playerID, true), global::CoroutineManager.GameState.kIngame); // KIP-VERIFY: original inlined BetSparkles(playerID, true)
								yield return global::CoroutineManager.FireCoroutine<TriviaRevealFlow>(Pulse(playerID, true), global::CoroutineManager.GameState.kIngame); // KIP-VERIFY: original inlined Pulse(playerID, true)
								yield return Singleton<global::WishWait>.Instance.WaitForSeconds(0.25f);
								yield return global::CoroutineManager.FireCoroutine<TriviaRevealFlow>(FlowBase.WaitForSpeechToFinishOrTimeout(), global::CoroutineManager.GameState.kIngame);
							}
						}
						yield return Singleton<global::WishWait>.Instance.WaitForSeconds(0.25f);
					}
				}
			}
		}

		private static void AddTargetProfilePictureToBalloon(KIPPlayerManager kipPlayerManager, AvatarManager avatarManager, string targetPlayerID, global::UnityEngine.Transform balloon)
		{
			global::UnityEngine.Texture2D betTexture = null;
			string avatarID = kipPlayerManager.GetAvatarIDForPlayer(targetPlayerID);
			avatarManager.GetAvatarBetTexture(avatarID, out betTexture); // KIP-VERIFY: original called private AvatarManager.GetAvatar and read m_AvatarData.m_BetTexture (inlined GetAvatarBetTexture)
			global::UnityEngine.Transform pop = global::Wish.Core.ComponentLookup.FindChildRecursive(balloon, "POP");
			global::UnityEngine.Material[] materials = pop.GetComponent<global::UnityEngine.Renderer>().sharedMaterials;
			for (int i = 0; i < materials.Length; i++)
			{
				if (materials[i] != null)
				{
					if (string.Equals(materials[i].name, "Balloon_Star_Front"))
					{
						materials[i].mainTexture = betTexture;
					}
				}
			}
		}

		public static global::System.Collections.IEnumerator BalloonPhase(int iteration, global::UnityEngine.Camera worldSpaceCamera)
		{
			global::Wish.PG.PlayerManager playerManager = global::Wish.Core.Singleton<global::Wish.PG.PlayerManager>.Instance;
			GameAudioManager gameAudioManager = Singleton<GameAudioManager>.Instance;
			TriviaScoreBalloons triviaScoreBalloons = Singleton<TriviaScoreBalloons>.Instance;
			global::Wish.PG.Clients clients = global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance;
			KIPPlayerManager kipPlayerManager = Singleton<KIPPlayerManager>.Instance;
			AvatarManager avatarManager = Singleton<AvatarManager>.Instance;
			ScoreBalloonView[] balloons = Singleton<PlayerPipManager>.Instance.SpawnBalloons();
			int currentPlayers = clients.GetCount();
			global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<int, int>> slotOrder = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<int, int>>();
			for (int i = 0; i < currentPlayers; i++)
			{
				slotOrder.Add(new global::System.Collections.Generic.KeyValuePair<int, int>(kipPlayerManager.GetScoreForPlayer(clients.GetNthClient(i).UID, KIPClient.Score.ScoreType.kAnswerScore), i));
			}
			slotOrder.Sort((global::System.Collections.Generic.KeyValuePair<int, int> x, global::System.Collections.Generic.KeyValuePair<int, int> y) => x.Key.CompareTo(y.Key));
			float waitTime = 0f;
			int offset;
			switch (currentPlayers) // KIP-VERIFY: offset read from a lookup table at 0x1311aa0 indexed by (currentPlayers + 10) & 0xF for 1..6 players, entry 8 otherwise; values read from the binary
			{
			case 1:
			case 2:
			case 3:
				offset = 2;
				break;
			case 4:
			case 5:
				offset = 1;
				break;
			default:
				offset = 0;
				break;
			}
			for (int i = 0; i < slotOrder.Count; i++)
			{
				if (balloons[slotOrder[i].Value + offset] != null)
				{
					int rank = currentPlayers - i;
					if (iteration == 1)
					{
						gameAudioManager.PlayRosetteEffect(rank);
					}
					else
					{
						gameAudioManager.PlayDiscoEffect(rank);
					}
					balloons[slotOrder[i].Value + offset].gameObject.SetActive(true);
					global::Wish.PG.Client client = global::Wish.PG.IClients_ExtensionMethods.GetClientFromSlot(clients, slotOrder[i].Value);
					string avatarID = kipPlayerManager.GetAvatarIDForPlayer(client.UID);
					global::UnityEngine.Transform avatar = avatarManager.GetPlayerAvatarRoot(avatarID);
					ScoreBalloon scoreBalloon = balloons[slotOrder[i].Value + offset].GetComponent<ScoreBalloon>();
					scoreBalloon.SetPosition(avatar.position); // KIP-VERIFY: original inlined SetPosition (Random.Range(1.9, 2.1) added to y)
					scoreBalloon.ResetStopWatch();
					yield return false;
					float animationTime = scoreBalloon.In(); // KIP-VERIFY: original inlined ScoreBalloon.In()
					waitTime = 0.3f;
					yield return Singleton<global::WishWait>.Instance.WaitForSeconds(waitTime);
					if (iteration == 1)
					{
						KIPClient kipClient = Clients_KIPExtensionMethods.GetKIPClient(global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance, client.UID);
						double answerTime = -1.0;
						if (kipClient != null)
						{
							answerTime = (double)kipClient.AnswerTime;
						}
						scoreBalloon.SetAnswerTime(global::System.Math.Round(answerTime, 2));
					}
					yield return Singleton<global::WishWait>.Instance.WaitForSeconds(0.6f);
				}
			}
			yield return Singleton<global::WishWait>.Instance.WaitForSeconds(0.6f);
			for (int i = 0; i < slotOrder.Count; i++)
			{
				if (balloons[slotOrder[i].Value + offset] != null)
				{
					waitTime = balloons[slotOrder[i].Value + offset].GetComponent<ScoreBalloon>().Pop();
					ScoreBalloon popBalloon = balloons[slotOrder[i].Value + offset].GetComponent<ScoreBalloon>();
					gameAudioManager.PlayAudio("ui_score_balloon_pop_play", 0f);
					if (iteration == 1)
					{
						popBalloon.ToggleAnswerTime(false); // KIP-VERIFY: original inlined ToggleAnswerTime(false) (m_StopWatchOut)
					}
				}
			}
			for (int i = 0; i < currentPlayers; i++)
			{
				string uid = clients.GetNthClient(i).UID;
				int answerScore = kipPlayerManager.GetScoreForPlayer(uid, KIPClient.Score.ScoreType.kAnswerScore);
				if (answerScore > 0)
				{
					if (balloons[offset + i] != null)
					{
						Singleton<PlayerPipManager>.Instance.TurnOnPopScoreDetails(uid, answerScore, waitTime, balloons[offset + i].transform.position, worldSpaceCamera);
					}
				}
			}
			yield return Singleton<global::WishWait>.Instance.WaitForSeconds(waitTime);
			for (int i = 0; i < currentPlayers; i++)
			{
				string uid = clients.GetNthClient(i).UID;
				int answerScore = kipPlayerManager.GetScoreForPlayer(uid, KIPClient.Score.ScoreType.kAnswerScore);
				if (answerScore > 0)
				{
					if (balloons[offset + i] != null)
					{
						string avatarID = kipPlayerManager.GetAvatarIDForPlayer(clients.GetNthClient(i).UID);
						AvatarController avatarController = avatarManager.GetAvatarController(avatarID); // KIP-VERIFY: original called private AvatarManager.GetAvatar and read m_Controller (inlined GetAvatarController)
						avatarController.WinState = (AvatarController.AvatarWinLoseState)0;
					}
				}
				int gameScore = kipPlayerManager.GetScoreForPlayer(uid, KIPClient.Score.ScoreType.kGameScore);
				kipPlayerManager.AwardScore(uid, answerScore + gameScore, KIPClient.Score.ScoreType.kGameScore);
			}
			yield return Singleton<global::WishWait>.Instance.WaitForSeconds(0.1f);
			triviaScoreBalloons.ResetBalloons();
			if (iteration == 1)
			{
				yield return CallFuncForCorrectAnsweredPlayers(BalloonSparkles);
			}
			else
			{
				yield return CallFuncForCorrectAnsweredPlayers(FlashpointSparkles);
			}
			yield return CallFuncForCorrectAnsweredPlayers(Pulse);
			yield return Singleton<global::WishWait>.Instance.WaitForSeconds(0.5f);
		}

		public static global::System.Collections.IEnumerator Pulse(string uid, bool correctlyAnswered)
		{
			return Singleton<PlayerPipManager>.Instance.Pulse(uid, correctlyAnswered, 0.5f);
		}

		public static global::System.Collections.IEnumerator BalloonSparkles(string uid, bool correctlyAnswered)
		{
			global::System.Collections.IEnumerator result = null;
			CameraManager cameraManager = Singleton<CameraManager>.Instance;
			PlayerPipManager playerPipManager = Singleton<PlayerPipManager>.Instance;
			if (correctlyAnswered)
			{
				result = playerPipManager.Sparkles(uid, correctlyAnswered, 8f, cameraManager.CurrentCamera.Camera); // KIP-VERIFY: Sparkles wrapper inlined; the camera argument is unused by SparkleTimer so its source is a guess
			}
			return result;
		}

		public static global::System.Collections.IEnumerator FlashpointSparkles(string uid, bool correctlyAnswered)
		{
			global::System.Collections.IEnumerator result = null;
			CameraManager cameraManager = Singleton<CameraManager>.Instance;
			PlayerPipManager playerPipManager = Singleton<PlayerPipManager>.Instance;
			if (correctlyAnswered)
			{
				result = playerPipManager.Sparkles(uid, correctlyAnswered, 8f, cameraManager.CurrentCamera.Camera); // KIP-VERIFY: Sparkles wrapper inlined; the camera argument is unused by SparkleTimer so its source is a guess
			}
			return result;
		}

		public static global::System.Collections.IEnumerator BetSparkles(string uid, bool correctlyAnswered)
		{
			global::System.Collections.IEnumerator result = null;
			CameraManager cameraManager = Singleton<CameraManager>.Instance;
			PlayerPipManager playerPipManager = Singleton<PlayerPipManager>.Instance;
			if (correctlyAnswered)
			{
				result = playerPipManager.Sparkles(uid, correctlyAnswered, 8f, cameraManager.CurrentCamera.Camera); // KIP-VERIFY: Sparkles wrapper inlined; the camera argument is unused by SparkleTimer so its source is a guess
			}
			return result;
		}

		private static global::System.Collections.IEnumerator ScoringUI(global::UnityEngine.Camera worldSpaceCamera)
		{
			global::Wish.PG.PlayerManager playerManager = global::Wish.Core.Singleton<global::Wish.PG.PlayerManager>.Instance;
			PowerPlayManager powerPlayManager = Singleton<PowerPlayManager>.Instance;
			GameAudioManager gameAudioManager = Singleton<GameAudioManager>.Instance;
			CommentaryManager commentaryManager = Singleton<CommentaryManager>.Instance;
			KIPPlayerManager kipPlayerManager = Singleton<KIPPlayerManager>.Instance;
			AvatarManager avatarManager = Singleton<AvatarManager>.Instance;
			PowerPlayResourceManager powerPlayResourceManager = Singleton<PowerPlayResourceManager>.Instance;
			global::Wish.PG.Clients clients = global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance;
			int currentPlayers = clients.GetCount();
			Singleton<PlayerPipManager>.Instance.ToggleAllPiPs(true);
			int correctAnswerIndex = TriviaScoringCalculation.GetCorrectAnswerIndex();
			bool allIncorrect = true;
			for (int i = 0; i < currentPlayers; i++)
			{
				global::Wish.PG.Client client = global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance.GetNthClient(i);
				global::Wish.PG.Player player = playerManager.GetPlayer(client.UID);
				int answer = -2;
				if (player != null)
				{
					answer = player.AnswerValue;
				}
				if (answer == correctAnswerIndex)
				{
					allIncorrect = false;
					break;
				}
			}
			commentaryManager.SetNextCommentaryPhaseAndStartComment(CommentaryManager.CommentPhase.AnswerResultIntro); // KIP-VERIFY: original called SetNextSpeechCommentaryPhase then SelectAndPlayComment if Enabled (inlined wrapper)
			if (!allIncorrect)
			{
				yield return global::CoroutineManager.FireCoroutine<TriviaRevealFlow>(AwardMultiplierScores(currentPlayers, playerManager, powerPlayManager, gameAudioManager, worldSpaceCamera), global::CoroutineManager.GameState.kIngame);
				Singleton<PowerPlayResourceManager>.Instance.ResolvePowerPlayDisplay(PowerPlay.PowerType.kFlashpoints);
				yield return global::CoroutineManager.FireCoroutine<TriviaRevealFlow>(AwardBetScores(correctAnswerIndex, currentPlayers, playerManager, powerPlayManager, gameAudioManager, worldSpaceCamera, avatarManager, kipPlayerManager), global::CoroutineManager.GameState.kIngame);
				Singleton<PowerPlayResourceManager>.Instance.ResolvePowerPlayDisplay(PowerPlay.PowerType.kBet);
				yield return Singleton<global::WishWait>.Instance.WaitForSeconds(1f);
			}
			else
			{
				yield return global::Wish.Parallels.WaitForAll(BetScoringTransitionFlowForIncorrect(), FlashPointScoringTransitionFlowForIncorrect());
			}
			yield return true;
		}

		private static global::System.Collections.IEnumerator BetScoringTransitionFlowForIncorrect()
		{
			global::Wish.PG.Clients clients = global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance;
			int currentPlayers = clients.GetCount();
			global::Wish.PG.PlayerManager playerManager = global::Wish.Core.Singleton<global::Wish.PG.PlayerManager>.Instance;
			global::PlayMakerFSM balloonFSM = null;
			global::HutongGames.PlayMaker.FsmEventTarget eventTarget = new global::HutongGames.PlayMaker.FsmEventTarget();
			eventTarget.target = global::HutongGames.PlayMaker.FsmEventTarget.EventTarget.Self;
			int balloonCount = 0;
			for (int i = 0; i < currentPlayers; i++)
			{
				string uid = global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance.GetNthClient(i).UID;
				int slot = playerManager.GetPlayerSlotIndex(uid);
				int powerPlayID;
				global::System.Collections.Generic.List<string> targetPlayerUIDs;
				Singleton<KIPPlayerManager>.Instance.GetQuestionPowerPlayForPlayer(uid, out powerPlayID, out targetPlayerUIDs);
				PowerPlay power = Singleton<PowerPlayManager>.Instance.GetPowerByID(powerPlayID);
				if (power != null && power.m_Type == PowerPlay.PowerType.kBet)
				{
					balloonFSM = Singleton<PowerPlayResourceManager>.Instance.RetrievePowerPlayAsset(PowerPlay.PowerType.kBet, slot, false).GetComponent<global::PlayMakerFSM>();
					if (balloonFSM != null)
					{
						balloonFSM.Fsm.Event(eventTarget, "2");
						balloonCount++;
					}
				}
			}
			yield return Singleton<global::WishWait>.Instance.WaitForSeconds(1.67f);
			for (int i = 0; i < currentPlayers; i++)
			{
				string uid = global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance.GetNthClient(i).UID;
				int slot = playerManager.GetPlayerSlotIndex(uid);
				int powerPlayID;
				global::System.Collections.Generic.List<string> targetPlayerUIDs;
				Singleton<KIPPlayerManager>.Instance.GetQuestionPowerPlayForPlayer(uid, out powerPlayID, out targetPlayerUIDs);
				PowerPlay power = Singleton<PowerPlayManager>.Instance.GetPowerByID(powerPlayID);
				if (power != null && power.m_Type == PowerPlay.PowerType.kBet)
				{
					balloonFSM = Singleton<PowerPlayResourceManager>.Instance.RetrievePowerPlayAsset(PowerPlay.PowerType.kBet, slot, false).GetComponent<global::PlayMakerFSM>();
					if (balloonFSM != null)
					{
						balloonFSM.Fsm.Event(eventTarget, "WRONG");
						balloonCount++;
					}
				}
			}
			if (balloonCount < 1)
			{
				yield break;
			}
			Singleton<GameAudioManager>.Instance.PlayAudio("ui_score_balloon_pop_play", 0.25f);
			yield return Singleton<global::WishWait>.Instance.WaitForSeconds(0.833f);
			Singleton<PowerPlayResourceManager>.Instance.ResolvePowerPlayDisplay(PowerPlay.PowerType.kBet);
		}

		private static global::System.Collections.IEnumerator FlashPointScoringTransitionFlowForIncorrect()
		{
			global::Wish.PG.Clients clients = global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance;
			int currentPlayers = clients.GetCount();
			global::Wish.PG.PlayerManager playerManager = global::Wish.Core.Singleton<global::Wish.PG.PlayerManager>.Instance;
			global::PlayMakerFSM balloonFSM = null;
			global::HutongGames.PlayMaker.FsmEventTarget eventTarget = new global::HutongGames.PlayMaker.FsmEventTarget();
			eventTarget.target = global::HutongGames.PlayMaker.FsmEventTarget.EventTarget.Self;
			int balloonCount = 0;
			for (int i = 0; i < currentPlayers; i++)
			{
				string uid = global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance.GetNthClient(i).UID;
				int slot = playerManager.GetPlayerSlotIndex(uid);
				int powerPlayID;
				global::System.Collections.Generic.List<string> targetPlayerUIDs;
				Singleton<KIPPlayerManager>.Instance.GetQuestionPowerPlayForPlayer(uid, out powerPlayID, out targetPlayerUIDs);
				PowerPlay power = Singleton<PowerPlayManager>.Instance.GetPowerByID(powerPlayID);
				if (power != null && power.m_Type == PowerPlay.PowerType.kFlashpoints)
				{
					balloonFSM = Singleton<PowerPlayResourceManager>.Instance.RetrievePowerPlayAsset(PowerPlay.PowerType.kFlashpoints, slot, false).GetComponent<global::PlayMakerFSM>();
					if (balloonFSM != null)
					{
						balloonFSM.Fsm.Event(eventTarget, "1");
						balloonCount++;
					}
				}
			}
			if (balloonCount < 1)
			{
				yield break;
			}
			yield return Singleton<global::WishWait>.Instance.WaitForSeconds(0.5f);
			for (int i = 0; i < currentPlayers; i++)
			{
				string uid = global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance.GetNthClient(i).UID;
				int slot = playerManager.GetPlayerSlotIndex(uid);
				int powerPlayID;
				global::System.Collections.Generic.List<string> targetPlayerUIDs;
				Singleton<KIPPlayerManager>.Instance.GetQuestionPowerPlayForPlayer(uid, out powerPlayID, out targetPlayerUIDs);
				PowerPlay power = Singleton<PowerPlayManager>.Instance.GetPowerByID(powerPlayID);
				if (power != null && power.m_Type == PowerPlay.PowerType.kFlashpoints)
				{
					balloonFSM = Singleton<PowerPlayResourceManager>.Instance.RetrievePowerPlayAsset(PowerPlay.PowerType.kFlashpoints, slot, false).GetComponent<global::PlayMakerFSM>();
					if (balloonFSM != null)
					{
						balloonFSM.Fsm.Event(eventTarget, "2");
					}
				}
			}
			yield return Singleton<global::WishWait>.Instance.WaitForSeconds(0.8f);
			Singleton<PowerPlayResourceManager>.Instance.ResolvePowerPlayDisplay(PowerPlay.PowerType.kFlashpoints);
		}

		private static global::System.Collections.IEnumerator CallFuncForCorrectAnsweredPlayers(global::KnowledgeIsPower.TriviaRevealFlow.MyFunction delgateFunc)
		{
			global::Wish.PG.PlayerManager playerManager = global::Wish.Core.Singleton<global::Wish.PG.PlayerManager>.Instance;
			global::System.Collections.IEnumerator[] enumerators = new global::System.Collections.IEnumerator[global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance.GetCount()];
			for (int i = 0; i < global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance.GetCount(); i++)
			{
				string uid = global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance.GetNthClient(i).UID;
				if (Singleton<KIPPlayerManager>.Instance.GetScoreForPlayer(uid, KIPClient.Score.ScoreType.kAnswerScore) > 0)
				{
					enumerators[i] = delgateFunc(uid, true);
				}
			}
			yield return global::Wish.Parallels.WaitForAll(enumerators);
		}

		public static string CurrentBetPlayer { get; set; }
		public static string CurrentFlashPointsPlayer { get; set; }
		public static int CurrentBetIteration { get; set; }
		public static int CurrentFlashPointsIteration { get; set; }

		public delegate global::System.Collections.IEnumerator MyFunction(string s, bool b);
	}
}
