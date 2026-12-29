namespace KnowledgeIsPower
{
	[global::System.Serializable]
	public class ClientSortingAnswer : global::JSONMessage, global::IValidatable
	{
		public int ClientSortingCorrectAnswerCount;
		public global::System.Collections.Generic.List<global::KnowledgeIsPower.ClientSortingAnswer.ClientPerSortAnswer> SortingAnswers;
		public ClientSortingAnswer()
		{
			ClientSortingCorrectAnswerCount = -1;
			SortingAnswers = new global::System.Collections.Generic.List<global::KnowledgeIsPower.ClientSortingAnswer.ClientPerSortAnswer>();
			TypeString = GetType().ToString(); // KIP-VERIFY: original called Object.GetType then virtual slot 3 (ToString) on the result
		}

		public bool GetIsValid()
		{
			return true;
		}

		protected override void MessageReset()
		{
			ClientSortingCorrectAnswerCount = -1;
			SortingAnswers = new global::System.Collections.Generic.List<global::KnowledgeIsPower.ClientSortingAnswer.ClientPerSortAnswer>();
		}

		[global::System.Serializable]
		public class ClientPerSortAnswer : object, global::Wish.Core.IPoolItem
		{
			public string AnswerID;
			public string AnswerBucketID;
			public bool Correct;
			public ClientPerSortAnswer()
			{
				AnswerID = string.Empty;
				AnswerBucketID = string.Empty;
			}

			public void Reset()
			{
				AnswerID = string.Empty;
				AnswerBucketID = string.Empty;
				Correct = false;
			}
		}
	}
}
