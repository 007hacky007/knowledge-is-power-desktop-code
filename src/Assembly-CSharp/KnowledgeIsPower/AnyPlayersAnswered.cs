namespace KnowledgeIsPower
{
	public class AnyPlayersAnswered : global::KnowledgeIsPower.FlowBase
	{
		private static bool m_Abort;
		public AnyPlayersAnswered() { }

		public static global::System.Collections.IEnumerator AnyPlayersAnsweredFlow_Internal(global::KnowledgeIsPower.AllPlayersAnswered.PlayersAnsweredType answerType, bool timed)
		{
			if (!timed)
			{
				global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.GameFlow>.Instance.GameIsWaiting = true;
			}
			m_Abort = false;
			bool allDone = true;
			bool anyDone = false;
			global::Wish.PG.PlayerManager playerManager = global::Wish.Core.Singleton<global::Wish.PG.PlayerManager>.Instance;
			global::TargetClientState targetClientState = global::Wish.Core.Singleton<global::TargetClientState>.Instance;
			while (!anyDone)
			{
				allDone = true;
				if (m_Abort)
				{
					break;
				}
				if (timed && !s_DefaultTimer.TimerActive)
				{
					break;
				}
				global::System.Collections.Generic.List<string> gamePlayerUIDs = playerManager.GetGamePlayerUIDs(); // KIP-VERIFY: original read private m_gamePlayerUIDs directly (inlined GetGamePlayerUIDs)
				for (int i = 0; i < gamePlayerUIDs.Count; i++)
				{
					if (!targetClientState.GetGamePlayerIsMissing(gamePlayerUIDs[i]) && answerType == global::KnowledgeIsPower.AllPlayersAnswered.PlayersAnsweredType.kCategorySelectOverride)
					{
						_ = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.KIPPlayerManager>.Instance; // KIP-VERIFY: result of Instance get is unused in the original; getter call kept
						string uid = gamePlayerUIDs[i];
						global::KnowledgeIsPower.KIPClient kipClient = global::KnowledgeIsPower.Clients_KIPExtensionMethods.GetKIPClient(global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance, uid);
						if (kipClient == null)
						{
							allDone = false;
						}
						else
						{
							int categorySelectionOverride = kipClient.CategorySelectionOverride;
							if (categorySelectionOverride >= 0)
							{
								anyDone = true;
							}
							else if (categorySelectionOverride != -1)
							{
								allDone = false;
							}
						}
					}
				}
				yield return null;
			}
			if (!timed)
			{
				global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.GameFlow>.Instance.GameIsWaiting = false;
			}
		}

		public static bool Abort
		{
			set
			{
				m_Abort = value;
			}
		}
	}
}
