namespace KnowledgeIsPower
{
	public class UpdateRound : global::KnowledgeIsPower.FlowBase
	{
		public UpdateRound() { }
		public static void UpdateRoundFlow_Internal()
		{
			global::KnowledgeIsPower.RoundManager instance = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.RoundManager>.Instance;
			global::KnowledgeIsPower.Game.RoundPair currentRoundPair = instance.CurrentRoundPair;
			instance.UpdateRound();
			if (currentRoundPair.m_isChallenge && instance.NewRound)
			{
				UpdatePlayerPositions();
			}
		}

		private static void UpdatePlayerPositions()
		{
			global::KnowledgeIsPower.KIPPlayerManager instance = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.KIPPlayerManager>.Instance;
			global::Wish.PG.Clients instance2 = global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance;
			int count = instance2.GetCount();
			for (int i = 0; i < count; i++)
			{
				global::KnowledgeIsPower.KIPClient nthKIPClient = global::KnowledgeIsPower.Clients_KIPExtensionMethods.GetNthKIPClient(instance2, i);
				nthKIPClient.LastChallengePosition = instance.GetPositionForScore(nthKIPClient.GetScore(global::KnowledgeIsPower.KIPClient.Score.ScoreType.kGameScore), global::KnowledgeIsPower.KIPClient.Score.ScoreType.kGameScore);
			}
		}
	}
}
