namespace KnowledgeIsPower
{
	[global::System.Serializable]
	public class ClientLinkingAnswer : global::JSONMessage, global::IValidatable
	{
		public int ClientLinkingCorrectAnswerCount;
		public global::System.Collections.Generic.List<global::KnowledgeIsPower.ClientLinkingAnswer.ClientPerLinkAnswer> ClientAnswers;
		public ClientLinkingAnswer()
		{
			ClientLinkingCorrectAnswerCount = -1;
			ClientAnswers = new global::System.Collections.Generic.List<global::KnowledgeIsPower.ClientLinkingAnswer.ClientPerLinkAnswer>();
			TypeString = GetType().ToString(); // KIP-VERIFY: original called Object.GetType then virtual slot 3 (ToString) on the result
		}

		public bool GetIsValid()
		{
			return true;
		}

		protected override void MessageReset()
		{
			ClientLinkingCorrectAnswerCount = -1;
			ClientAnswers = new global::System.Collections.Generic.List<global::KnowledgeIsPower.ClientLinkingAnswer.ClientPerLinkAnswer>();
		}

		[global::System.Serializable]
		public class ClientPerLinkAnswer : object, global::Wish.Core.IPoolItem
		{
			public string FromID;
			public string ToID;
			public bool Correct;
			public ClientPerLinkAnswer()
			{
				FromID = string.Empty;
				ToID = string.Empty;
			}

			public void Reset()
			{
				FromID = string.Empty;
				ToID = string.Empty;
				Correct = false;
			}
		}
	}
}
