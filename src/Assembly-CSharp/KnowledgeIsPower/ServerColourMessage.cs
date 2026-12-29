namespace KnowledgeIsPower
{
	[global::System.Serializable]
	public class ServerColourMessage : global::JSONMessage, global::IValidatable
	{
		public global::UnityEngine.Color BackgroundTint;
		public global::UnityEngine.Color PrimaryTint;
		public global::UnityEngine.Color SecondaryTint;
		public bool Rainbow;
		public global::KnowledgeIsPower.Round.RoundType RoundType;
		public ServerColourMessage()
		{
			BackgroundTint = new global::UnityEngine.Color(0f, 0f, 0f, 1f);
			PrimaryTint = new global::UnityEngine.Color(0f, 0f, 0f, 1f);
			SecondaryTint = new global::UnityEngine.Color(0f, 0f, 0f, 1f);
			RoundType = (global::KnowledgeIsPower.Round.RoundType)(-1);
			TypeString = GetType().ToString(); // KIP-VERIFY: original called Object.GetType then virtual slot 3 (ToString) on the result
		}

		public bool GetIsValid()
		{
			return true;
		}

		protected override void MessageReset()
		{
			BackgroundTint = new global::UnityEngine.Color(0f, 0f, 0f, 1f);
			PrimaryTint = new global::UnityEngine.Color(0f, 0f, 0f, 1f);
			SecondaryTint = new global::UnityEngine.Color(0f, 0f, 0f, 1f);
			RoundType = (global::KnowledgeIsPower.Round.RoundType)(-1);
		}
	}
}
