namespace KnowledgeIsPower
{
	public class TriviaPoseQuestion : global::KnowledgeIsPower.FlowBase
	{
		public TriviaPoseQuestion() { }

		public static global::System.Collections.IEnumerator TriviaPoseQuestion_Internal()
		{
			global::KnowledgeIsPower.QuestionManager questionManager = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.QuestionManager>.Instance;
			global::RandomQuestionDisplay randomQuestionDisplay = global::KnowledgeIsPower.SimpleSingleton<global::RandomQuestionDisplay>.Instance;
			global::KnowledgeIsPower.GameAudioManager gameAudioManager = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.GameAudioManager>.Instance;
			global::KnowledgeIsPower.QuestionSet questionSet = questionManager.GetQuestionSet(global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.RoundManager>.Instance.CurrentRoundType);
			global::KnowledgeIsPower.MultiTextTriviaQuestionSet.MultiTextTriviaQuestion question = null;
			if (questionSet != null)
			{
				global::KnowledgeIsPower.QuestionSet.Question currentQuestion;
				questionSet.GetCurrentQuestion(out currentQuestion); // KIP-VERIFY: original read m_CurrentQuestion directly (protected field, inlined accessor)
				question = currentQuestion as global::KnowledgeIsPower.MultiTextTriviaQuestionSet.MultiTextTriviaQuestion;
			}
			yield return global::CoroutineManager.FireCoroutine<global::KnowledgeIsPower.TriviaPoseQuestion>(SetTrackingItem(global::ReceivedItemTracker.Item.ResourcesConfirmation, false), global::CoroutineManager.GameState.kIngame);
			yield return global::CoroutineManager.FireCoroutine<global::KnowledgeIsPower.TriviaPoseQuestion>(WaitForAllNetworkTransfers(true), global::CoroutineManager.GameState.kIngame);
			randomQuestionDisplay.ResetRandomAnswers(4, true);
			if (OnQuestionAsked != null)
			{
				OnQuestionAsked();
			}
			gameAudioManager.PlayAudio("ui_general_answer_question_phase_play", 0f);
			gameAudioManager.PlayAudio("music_trivia_state_04"); // KIP-VERIFY: original called m_AudioManager.PlayAudio directly (inlined GameAudioManager.PlayAudio)
			global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.Interstitial>.Instance.HandBoard.SetLookAtPhoneText(global::Localisation.GetString("Question_Prompt")); // KIP-VERIFY: original set m_lookAtPhoneLabel.text directly (inlined SetLookAtPhoneText)
			yield return global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.Interstitial>.Instance.ShowLookAtPhone();
			yield return global::Wish.Parallels.WaitForAll(new global::System.Collections.IEnumerator[]
			{
				WaitForPostingMessages(question, randomQuestionDisplay),
				global::KnowledgeIsPower.Singleton<global::WishWait>.Instance.WaitForSeconds(1f)
			});
			yield return global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.Interstitial>.Instance.ShowTimer(true, true, 0f);
			s_DefaultTimer.StartTimer();
		}

		private static global::System.Collections.IEnumerator WaitForPostingMessages(global::KnowledgeIsPower.MultiTextTriviaQuestionSet.MultiTextTriviaQuestion question, global::RandomQuestionDisplay randomQuestionDisplay)
		{
			global::Wish.PG.PlayerManager playerManager = global::Wish.Core.Singleton<global::Wish.PG.PlayerManager>.Instance;
			global::KnowledgeIsPower.PowerPlayManager powerPlayManager = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.PowerPlayManager>.Instance;
			global::TargetClientState targetClientState = global::Wish.Core.Singleton<global::TargetClientState>.Instance;
			global::KnowledgeIsPower.RoundManager roundManager = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.RoundManager>.Instance;
			global::KnowledgeIsPower.KIPPlayerManager kipPlayerManager = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.KIPPlayerManager>.Instance;
			global::KnowledgeIsPower.AvatarManager avatarManager = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.AvatarManager>.Instance;
			global::Wish.PG.Clients clients = global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance;
			global::KnowledgeIsPower.ScenarioColouriser scenarioColouriser = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.ScenarioColouriser>.Instance;
			yield return WaitForAllNetworkTransfers(true);
			int currentPlayers = clients.GetCount();
			for (int i = 0; i < currentPlayers; i++)
			{
				string playerID = clients.GetNthClient(i).UID;
				StartTimeForPlayer(playerManager, powerPlayManager, targetClientState, roundManager, playerID, question, randomQuestionDisplay.RandomOrder, currentPlayers, scenarioColouriser);
			}
			yield return WaitForAllNetworkTransfers(true);
		}

		private static void StartTimeForPlayer(global::Wish.PG.PlayerManager playerManager, global::KnowledgeIsPower.PowerPlayManager powerPlayManager, global::TargetClientState targetClientState, global::KnowledgeIsPower.RoundManager roundManager, string playerID, global::KnowledgeIsPower.MultiTextTriviaQuestionSet.MultiTextTriviaQuestion question, global::System.Collections.Generic.List<int> randomisedPositions, int currentPlayers, global::KnowledgeIsPower.ScenarioColouriser scenarioColouriser)
		{
			global::KnowledgeIsPower.ServerBeginTriviaAnsweringPhase message = global::Wish.Core.Singleton<global::MessageFactory>.Instance.Factory.GetMember<global::KnowledgeIsPower.ServerBeginTriviaAnsweringPhase>();
			float questionDuration = roundManager.GetRoundAnswerTime(); // KIP-VERIFY: original called private GetCurrentRound() then read m_AnswerDuration (0 if null), inlined GetRoundAnswerTime
			message.QuestionID = question.m_QuestionID;
			message.QuestionText = global::Localisation.GetString(question.m_QuestionTextID);
			message.QuestionDuration = questionDuration;
			message.RoundType = roundManager.CurrentRoundType; // KIP-VERIFY: original inlined m_Rounds[m_CurrentRoundIndex] round type lookup, -1 if out of range
			for (int i = 0; i < 4; i++)
			{
				global::KnowledgeIsPower.ServerBeginTriviaAnsweringPhase.TriviaAnswer answer = global::KnowledgeIsPower.TriviaMessages.GetTriviaMember();
				answer.DisplayIndex = i;
				answer.DisplayText = global::Localisation.GetString(question.m_TextAnswers[randomisedPositions[i]].m_TextAnswerID);
				answer.IsCorrect = question.m_TextAnswers[randomisedPositions[i]].m_IsCorrect;
				message.Answers.Add(answer);
			}
			AddPowerPlaysToPoseQuestionMessage(playerManager, powerPlayManager, playerID, currentPlayers, message);
			message.BackgroundTint = scenarioColouriser.BackgroundTint; // KIP-VERIFY: original read m_CachedBackgroundTint
			message.PrimaryTint = scenarioColouriser.PrimaryTint; // KIP-VERIFY: original read m_CachedPrimaryTint
			message.SecondaryTint = scenarioColouriser.SecondaryTint; // KIP-VERIFY: original read m_CachedSecondaryTint
			if (targetClientState.GetActivePlayerUIDs().Contains(playerID)) // KIP-VERIFY: original called UpdateActivePlayerList then read m_activePlayerUIDs (GetActivePlayerUIDs)
			{
				targetClientState.SendToClient(message, playerID);
			}
			global::Wish.Core.Singleton<global::MessageFactory>.Instance.Factory.ReturnMember(message);
		}

		public static void AddPowerPlaysToPoseQuestionMessage(global::Wish.PG.PlayerManager playerManager, global::KnowledgeIsPower.PowerPlayManager powerPlayManager, string playerID, int currentPlayers, global::KnowledgeIsPower.ServerBeginTriviaAnsweringPhase message)
		{
			int powerPlayID = 0;
			global::System.Collections.Generic.List<string> targetPlayerUIDs = null;
			global::System.Collections.Generic.Dictionary<global::KnowledgeIsPower.PowerPlay.PowerType, global::System.Collections.Generic.List<int>> powerPlays = new global::System.Collections.Generic.Dictionary<global::KnowledgeIsPower.PowerPlay.PowerType, global::System.Collections.Generic.List<int>>(10);
			for (int i = 0; i < currentPlayers; i++)
			{
				global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.KIPPlayerManager>.Instance.GetQuestionPowerPlayForPlayer(global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance.GetNthClient(i).UID, out powerPlayID, out targetPlayerUIDs);
				global::KnowledgeIsPower.PowerPlay powerPlay = powerPlayManager.GetPowerByID(powerPlayID);
				global::Wish.PG.Client client = global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance.GetNthClient(i);
				if (powerPlay != null)
				{
					for (int j = 0; j < powerPlay.m_ClientEffects.Count; j++)
					{
						AssignPowerPlay(playerManager, playerID, client.UID, targetPlayerUIDs, powerPlays, powerPlay.m_ClientEffects[j]);
					}
				}
			}
			for (int k = 0; k < powerPlays.Count; k++)
			{
				global::System.Collections.Generic.KeyValuePair<global::KnowledgeIsPower.PowerPlay.PowerType, global::System.Collections.Generic.List<int>> pair = global::System.Linq.Enumerable.ElementAt(powerPlays, k);
				if (pair.Value.Count != 0)
				{
					global::KnowledgeIsPower.ServerBeginTriviaAnsweringPhase.PowerPlayEffect effect = global::KnowledgeIsPower.TriviaMessages.GetPowerPlayMember();
					effect.PowerType = pair.Key;
					effect.Culprits = pair.Value;
					effect.Count = pair.Value.Count;
					message.PowerPlays.Add(effect);
				}
			}
			for (int l = 0; l < currentPlayers; l++)
			{
				global::KnowledgeIsPower.KIPClient kipClient = global::KnowledgeIsPower.Clients_KIPExtensionMethods.GetNthKIPClient(global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance, l);
				global::KnowledgeIsPower.PowerPlayMessages.PowerPlayPlayer powerPlayPlayer = global::KnowledgeIsPower.PowerPlayMessages.GetPowerPlayPlayerMember();
				global::Wish.PG.Player slotPlayer = global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance.GetNthClient(l).player;
				int slotIndex = -1;
				if (slotPlayer != null && slotPlayer.PlayerSlot != null)
				{
					slotIndex = slotPlayer.PlayerSlot.SlotIndex;
				}
				powerPlayPlayer.SlotIndex = slotIndex;
				string name = string.Empty;
				global::Wish.PG.Player namePlayer = playerManager.GetPlayer(kipClient.UID);
				if (namePlayer != null)
				{
					name = namePlayer.Name;
				}
				powerPlayPlayer.Name = name;
				powerPlayPlayer.ImageGUID = kipClient.ResourceGUIDForDistribution.ToString(); // KIP-VERIFY: original called an internal Guid format helper with mode 1
				powerPlayPlayer.Self = string.Equals(kipClient.UID, playerID);
				message.PowerPlayPlayers.Add(powerPlayPlayer);
			}
		}

		private static void AssignPowerPlay(global::Wish.PG.PlayerManager playerManager, string victimPlayerId, string assailantPlayerId, global::System.Collections.Generic.List<string> targetPlayerUIDs, global::System.Collections.Generic.Dictionary<global::KnowledgeIsPower.PowerPlay.PowerType, global::System.Collections.Generic.List<int>> powerPlays, global::KnowledgeIsPower.PowerPlay.PowerType power)
		{
			if (targetPlayerUIDs.Contains(victimPlayerId))
			{
				if (!powerPlays.ContainsKey(power))
				{
					powerPlays.Add(power, new global::System.Collections.Generic.List<int>());
				}
				global::System.Collections.Generic.List<int> list = powerPlays[power];
				list.Add(playerManager.GetPlayerSlotIndex(assailantPlayerId));
			}
		}

		public static event global::System.Action OnQuestionAsked;
	}
}
