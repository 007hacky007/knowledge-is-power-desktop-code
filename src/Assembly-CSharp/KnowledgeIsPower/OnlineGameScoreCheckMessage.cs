namespace KnowledgeIsPower
{
	[global::System.Serializable]
	public class OnlineGameScoreCheckMessage : global::JSONMessage, global::IValidatable
	{
		public global::System.Collections.Generic.Dictionary<string, int> GameScores;
		public OnlineGameScoreCheckMessage()
		{
			GameScores = new global::System.Collections.Generic.Dictionary<string, int>(10);
			TypeString = GetType().ToString(); // KIP-VERIFY: original called Object.GetType then virtual slot 3 (ToString) on the result
		}

		public bool GetIsValid()
		{
			return 0 < GameScores.Count;
		}

		protected override void MessageReset()
		{
			GameScores.Clear();
		}
	}
}
