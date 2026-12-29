namespace KnowledgeIsPower
{
	public class AllPlayersAnswered : global::KnowledgeIsPower.FlowBase
	{
		public AllPlayersAnswered() { }

		public static global::System.Collections.IEnumerator AllPlayersAnsweredFlow_Internal(global::KnowledgeIsPower.AllPlayersAnswered.PlayersAnsweredType answerType, bool timed, bool DEBUG_SKIP = false)
		{
			if (!timed)
			{
				global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.GameFlow>.Instance.GameIsWaiting = true;
			}
			while (!AllPlayersAnsweredFlow(answerType, timed, DEBUG_SKIP))
			{
				yield return null;
			}
			global::KnowledgeIsPower.QuestionManager.CurrentChoice currentChoice = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.QuestionManager>.Instance.GetCurrentChoice(); // KIP-VERIFY: original read m_CurrentChoice directly; value unused afterwards
			global::KnowledgeIsPower.FlowBase.s_CurrentCategory.TurnOffCategory();
			if (!timed)
			{
				global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.GameFlow>.Instance.GameIsWaiting = false;
			}
		}

		public static bool AllPlayersAnsweredFlow(global::KnowledgeIsPower.AllPlayersAnswered.PlayersAnsweredType answerType, bool timed, bool DEBUG_SKIP = false)
		{
			// KIP-VERIFY: pseudocode shows only the loop shell (switch jump table unrecovered); per-type cases decoded from the disassembly of the 101 build
			global::Wish.PG.PlayerManager playerManager = global::Wish.Core.Singleton<global::Wish.PG.PlayerManager>.Instance;
			global::TargetClientState targetClientState = global::Wish.Core.Singleton<global::TargetClientState>.Instance;
			if (timed && !s_DefaultTimer.TimerActive)
			{
				return true;
			}
			if (!DEBUG_SKIP)
			{
				global::System.Collections.Generic.List<string> gamePlayerUIDs = playerManager.GetGamePlayerUIDs(); // KIP-VERIFY: original read m_gamePlayerUIDs directly (inlined)
				for (int i = 0; i < gamePlayerUIDs.Count; i++)
				{
					string uid = gamePlayerUIDs[i];
					if (targetClientState.GetGamePlayerIsMissing(uid))
					{
						continue;
					}
					switch (answerType)
					{
					case PlayersAnsweredType.kCategorySelect:
						if (global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.KIPPlayerManager>.Instance.GetCategorySelection(uid) <= (int)global::Wish.PG.Player.AnswerState.NoAnswerFromClient)
						{
							return false;
						}
						break;
					case PlayersAnsweredType.kPowerPlay:
					{
						int powerPlayID;
						global::System.Collections.Generic.List<string> targetPlayerIds;
						bool hasPowerPlay = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.KIPPlayerManager>.Instance.GetQuestionPowerPlayForPlayer(uid, out powerPlayID, out targetPlayerIds);
						if (!hasPowerPlay || powerPlayID <= (int)global::Wish.PG.Player.AnswerState.NoAnswerFromClient)
						{
							return false;
						}
						break;
					}
					case PlayersAnsweredType.kTriviaAnswer:
						if (playerManager.GetAnswerValue(uid) == (int)global::Wish.PG.Player.AnswerState.NoAnswerFromClient) // cmpl $-2 / jne at 0x6fe1ae (Opus review)
						{
							return false;
						}
						break;
					case PlayersAnsweredType.kGuesstimateAnswer:
						if (global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.KIPPlayerManager>.Instance.GetGuesstimateAnswerValue(uid) == global::KnowledgeIsPower.KIPClient.AnswerStateNoGuesstimateAnswerFromClient)
						{
							return false;
						}
						break;
					case PlayersAnsweredType.kCategorySelectOverride:
					{
						// KIP-VERIFY: the three KIPPlayerManager getters are called but their results are unused in the compiled code
						float overrideTime;
						global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.KIPPlayerManager>.Instance.GetCategorySelection(uid);
						global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.KIPPlayerManager>.Instance.GetCategorySelectionOverride(uid, out overrideTime);
						global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.KIPPlayerManager>.Instance.GetCategorySelectionOverrideCount(uid);
						break;
					}
					case PlayersAnsweredType.kLinkingAnswer:
						if (playerManager.GetAnswerValue(uid) == (int)global::Wish.PG.Player.AnswerState.NoAnswerFromClient) // cmpl $-2 / jne at 0x6fe1ae (Opus review)
						{
							return false;
						}
						break;
					}
				}
			}
			return true;
		}

		public enum PlayersAnsweredType : int
		{
			kCategorySelect = 1,
			kPowerPlay = 2,
			kTriviaAnswer = 3,
			kGuesstimateAnswer = 4,
			kCategorySelectOverride = 5,
			kLinkingAnswer = 6,
		}
	}
}
