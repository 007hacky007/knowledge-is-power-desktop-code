namespace KnowledgeIsPower
{
	public class TriviaScoringCalculation : global::KnowledgeIsPower.FlowBase
	{
		public static int s_playerMultiplier = 100;
		public static int s_twoPlayerMultiplier = 200;
		public static int s_twoPlayerFirstPlaceBonus = 50;
		public TriviaScoringCalculation() { }

		public static global::System.Collections.IEnumerator TriviaScoringCalculation_Internal()
		{
			global::Wish.PG.PlayerManager playerManager = global::Wish.Core.Singleton<global::Wish.PG.PlayerManager>.Instance;
			global::TargetClientState targetClientState = global::Wish.Core.Singleton<global::TargetClientState>.Instance;
			global::KnowledgeIsPower.RoundManager roundManager = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.RoundManager>.Instance;
			global::KnowledgeIsPower.KIPPlayerManager kipPlayerManager = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.KIPPlayerManager>.Instance;
			global::Wish.PG.Clients clients = global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance;
			s_DefaultTimer.StopTimer();
			yield return global::CoroutineManager.FireCoroutine<global::KnowledgeIsPower.TriviaScoringCalculation>(WaitForAllNetworkTransfers(true), global::CoroutineManager.GameState.kIngame);
			int currentPlayers = global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance.GetCount();
			int correctAnswerIndex = GetCorrectAnswerIndex();
			float roundAnswerTime = roundManager.GetRoundAnswerTime(); // KIP-VERIFY: original called private GetCurrentRound() then read m_AnswerDuration (0 if null), inlined GetRoundAnswerTime
			AwardQuestionAndBetScores(playerManager, kipPlayerManager, clients, currentPlayers, correctAnswerIndex, roundAnswerTime);
			global::KnowledgeIsPower.PowerPlayManager powerPlayManager = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.PowerPlayManager>.Instance;
			if (currentPlayers < 3)
			{
				AwardPowerPlaysTwoPlayer(playerManager, kipPlayerManager, clients, powerPlayManager, currentPlayers);
			}
			else
			{
				AwardPowerPlays(playerManager, kipPlayerManager, clients, powerPlayManager, currentPlayers);
			}
			targetClientState.SetHoldingScreen(string.Empty, global::NetworkLibrary.eHoldingScreenType.LOOK_AT_TV); // KIP-VERIFY: original inlined SetHoldingScreen (m_continueButton=false, SetAllPlayersTargetMode(2), holding message action 5, type 4, OtherPlayerIndex -1, SendToActiveClients_IfOfflineOrHost)
			global::PreemptiveResourceSender.SetEnableNonEssentialTransfers(true); // KIP-VERIFY: original wrote ms_nonEssentialTransfersEnabled directly
			global::PreemptiveResourceSender.SetEnableThumbnailSending(global::OnlineLookup.Manager.IsOnlineGameActive); // KIP-VERIFY: interface slot 0x12 on IOnlineManager (bool getter), guessed IsOnlineGameActive; wrote ms_thumbnailSendingEnabled directly
		}

		public static int GetCorrectAnswerIndex()
		{
			global::KnowledgeIsPower.QuestionSet questionSet = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.QuestionManager>.Instance.GetQuestionSet(global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.RoundManager>.Instance.CurrentRoundType);
			global::KnowledgeIsPower.MultiTextTriviaQuestionSet.MultiTextTriviaQuestion question = null;
			if (questionSet != null)
			{
				global::KnowledgeIsPower.QuestionSet.Question currentQuestion;
				questionSet.GetCurrentQuestion(out currentQuestion); // KIP-VERIFY: original read m_CurrentQuestion directly (protected field, inlined accessor)
				question = currentQuestion as global::KnowledgeIsPower.MultiTextTriviaQuestionSet.MultiTextTriviaQuestion;
			}
			for (int i = 0; i < question.m_TextAnswers.Count; i++)
			{
				if (question.m_TextAnswers[i].m_IsCorrect)
				{
					return i;
				}
			}
			return 0;
		}

		private static void AwardQuestionAndBetScores(global::Wish.PG.PlayerManager playerManager, global::KnowledgeIsPower.KIPPlayerManager kipPlayerManager, global::Wish.PG.Clients clients, int currentPlayers, int correctAnswerIndex, float roundAnswerTime)
		{
			for (int i = 0; i < currentPlayers; i++)
			{
				string uid = clients.GetNthClient(i).UID;
				global::Wish.PG.Player player = playerManager.GetPlayer(uid);
				int answer = -2;
				if (player != null)
				{
					answer = player.AnswerValue;
				}
				int score = 0;
				if (answer == correctAnswerIndex)
				{
					score = CalculateScoreForPlayerAnswerTime(playerManager, kipPlayerManager, clients, correctAnswerIndex, roundAnswerTime, uid);
				}
				kipPlayerManager.AwardScore(uid, score, global::KnowledgeIsPower.KIPClient.Score.ScoreType.kAnswerScore);
			}
		}

		private static int CalculateScoreForPlayerAnswerTime(global::Wish.PG.PlayerManager playerManager, global::KnowledgeIsPower.KIPPlayerManager kipPlayerManager, global::Wish.PG.Clients clients, int correctAnswerIndex, float roundAnswerTime, string playerID)
		{
			int count = clients.GetCount();
			global::KnowledgeIsPower.KIPClient kipClient = global::KnowledgeIsPower.Clients_KIPExtensionMethods.GetKIPClient(global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance, playerID);
			float targetAnswerTime;
			if (kipClient == null)
			{
				targetAnswerTime = -1f;
			}
			else
			{
				targetAnswerTime = kipClient.AnswerTime;
			}
			int result;
			if (count == 2)
			{
				int score = (int)((1f - targetAnswerTime / roundAnswerTime) * (float)s_twoPlayerMultiplier / 10f) * 10;
				int position = kipPlayerManager.GetPositionForAnswerTime(targetAnswerTime, (float)correctAnswerIndex);
				if (position == 1)
				{
					score += s_twoPlayerFirstPlaceBonus;
				}
				result = 10;
				if (score != 0)
				{
					result = score;
				}
			}
			else
			{
				int position = kipPlayerManager.GetPositionForAnswerTime(targetAnswerTime, (float)correctAnswerIndex);
				result = (count + 1 - position) * s_playerMultiplier;
			}
			return result;
		}

		private static void AllCorrectAllIncorrect(global::Wish.PG.PlayerManager playerManager, global::KnowledgeIsPower.KIPPlayerManager kipPlayerManager, global::Wish.PG.Clients clients, int currentPlayers, int correctAnswerIndex, ref bool allCorrect, ref bool allIncorrect)
		{
			for (int i = 0; i < currentPlayers; i++)
			{
				global::Wish.PG.Player player = playerManager.GetPlayer(clients.GetNthClient(i).UID);
				int answer = -2;
				if (player != null)
				{
					answer = player.AnswerValue;
				}
				if (answer == correctAnswerIndex)
				{
					allIncorrect = false;
				}
				else
				{
					allCorrect = false;
				}
			}
		}

		private static void AwardPowerPlays(global::Wish.PG.PlayerManager playerManager, global::KnowledgeIsPower.KIPPlayerManager kipPlayerManager, global::Wish.PG.Clients clients, global::KnowledgeIsPower.PowerPlayManager powerPlayManager, int currentPlayers)
		{
			for (int i = 0; i < currentPlayers; i++)
			{
				string uid = clients.GetNthClient(i).UID;
				int score = kipPlayerManager.GetScoreForPlayer(uid, global::KnowledgeIsPower.KIPClient.Score.ScoreType.kAnswerScore);
				global::System.Collections.Generic.List<int> positionalPowerPlays = GetPositionalPowerPlaysExludingLastUsedAndCurrent(uid, playerManager, kipPlayerManager, powerPlayManager);
				global::KnowledgeIsPower.KIPClient kipClient = global::KnowledgeIsPower.Clients_KIPExtensionMethods.GetKIPClient(global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance, uid);
				global::System.Collections.Generic.Dictionary<int, global::KnowledgeIsPower.KIPClient.PowerPlaySlot> slots = null;
				if (kipClient != null)
				{
					slots = kipClient.PowerPlaySlots;
				}
				if (slots[0].m_PowerPlayID != -1)
				{
					slots[0].m_New = false;
				}
				if (slots[1].m_PowerPlayID != -1)
				{
					slots[1].m_New = false;
				}
				if (slots[2].m_PowerPlayID != -1)
				{
					slots[2].m_New = false;
				}
				global::KnowledgeIsPower.KIPClient.PowerPlaySlot firstSlot = slots[0];
				if (score < 1)
				{
					global::KnowledgeIsPower.KIPClient.PowerPlaySlot discardedSlot1 = slots[1]; // KIP-VERIFY: result unused in the original binary, call kept for evaluation order
					global::KnowledgeIsPower.KIPClient.PowerPlaySlot discardedSlot2 = slots[2]; // KIP-VERIFY: result unused in the original binary, call kept for evaluation order
				}
				else
				{
					int slotIndex = 0;
					if (firstSlot.m_PowerPlayID != -1)
					{
						slotIndex = 1;
						if (slots[1].m_PowerPlayID != -1)
						{
							slotIndex = 2;
							if (slots[2].m_PowerPlayID != -1)
							{
								continue;
							}
						}
					}
					slots[slotIndex].m_PowerPlayID = positionalPowerPlays[global::UnityEngine.Random.Range(0, positionalPowerPlays.Count)];
					slots[slotIndex].m_New = true;
				}
			}
		}

		public static global::System.Collections.Generic.List<int> GetPositionalPowerPlaysExludingLastUsedAndCurrent(string playerID, global::Wish.PG.PlayerManager playerManager, global::KnowledgeIsPower.KIPPlayerManager kipPlayerManager, global::KnowledgeIsPower.PowerPlayManager powerPlayManager)
		{
			int powerPlayID = 0;
			global::System.Collections.Generic.List<string> targetPlayerIds = null;
			int score = kipPlayerManager.GetScoreForPlayer(playerID, global::KnowledgeIsPower.KIPClient.Score.ScoreType.kGameScore);
			int distance = kipPlayerManager.GetDistanceForScore(score);
			global::System.Collections.Generic.List<int> list = new global::System.Collections.Generic.List<int>(powerPlayManager.GetPositionalPowerIDs(distance));
			kipPlayerManager.GetQuestionPowerPlayForPlayer(playerID, out powerPlayID, out targetPlayerIds);
			list.Remove(powerPlayID);
			global::KnowledgeIsPower.KIPClient kipClient = global::KnowledgeIsPower.Clients_KIPExtensionMethods.GetKIPClient(global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance, playerID);
			global::System.Collections.Generic.Dictionary<int, global::KnowledgeIsPower.KIPClient.PowerPlaySlot> slots = null;
			if (kipClient != null)
			{
				slots = kipClient.PowerPlaySlots;
			}
			foreach (global::System.Collections.Generic.KeyValuePair<int, global::KnowledgeIsPower.KIPClient.PowerPlaySlot> pair in slots)
			{
				list.Remove(pair.Value.m_PowerPlayID);
			}
			return list;
		}

		private static void AwardPowerPlaysTwoPlayer(global::Wish.PG.PlayerManager playerManager, global::KnowledgeIsPower.KIPPlayerManager kipPlayerManager, global::Wish.PG.Clients clients, global::KnowledgeIsPower.PowerPlayManager powerPlayManager, int currentPlayers)
		{
			for (int i = 0; i < currentPlayers; i++)
			{
				string playerID = clients.GetNthClient(i).UID;
				global::System.Collections.Generic.List<int> positionalPowerPlays = GetPositionalPowerPlaysExludingLastUsedAndCurrent(playerID, playerManager, kipPlayerManager, powerPlayManager);
				global::KnowledgeIsPower.KIPClient kipClient = global::KnowledgeIsPower.Clients_KIPExtensionMethods.GetKIPClient(global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance, playerID);
				global::System.Collections.Generic.Dictionary<int, global::KnowledgeIsPower.KIPClient.PowerPlaySlot> slots = null;
				if (kipClient != null)
				{
					slots = kipClient.PowerPlaySlots;
				}
				foreach (global::System.Collections.Generic.KeyValuePair<int, global::KnowledgeIsPower.KIPClient.PowerPlaySlot> pair in slots)
				{
					global::KnowledgeIsPower.KIPClient.PowerPlaySlot slot = pair.Value;
					if (slot.m_PowerPlayID == -1 && positionalPowerPlays.Count != 0)
					{
						int index = global::UnityEngine.Random.Range(0, positionalPowerPlays.Count);
						slot.m_PowerPlayID = positionalPowerPlays[index];
						positionalPowerPlays.RemoveAt(index);
						slot.m_New = true;
					}
					else
					{
						slot.m_New = false;
					}
				}
			}
		}
	}
}
