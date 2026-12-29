namespace KnowledgeIsPower
{
	[global::System.Serializable]
	public class ServerBeginLinkingAnsweringPhase : global::JSONMessage, global::IValidatable
	{
		public string QuestionID;
		public string QuestionText;
		public float QuestionDuration;
		public global::System.Collections.Generic.List<global::KnowledgeIsPower.ServerBeginLinkingAnsweringPhase.LinkingAnswer> LinkingAnswers;
		public ServerBeginLinkingAnsweringPhase()
		{
			QuestionID = string.Empty;
			QuestionText = string.Empty;
			LinkingAnswers = new global::System.Collections.Generic.List<global::KnowledgeIsPower.ServerBeginLinkingAnsweringPhase.LinkingAnswer>();
			TypeString = GetType().ToString(); // KIP-VERIFY: original called Object.GetType then virtual slot 3 (ToString) on the result
		}

		public bool GetIsValid()
		{
			if (string.Equals(QuestionID, string.Empty))
			{
				return false;
			}
			if (string.Equals(QuestionText, string.Empty))
			{
				return false;
			}
			if (QuestionDuration != 0f)
			{
				return LinkingAnswers.Count != 0;
			}
			return false;
		}

		protected override void MessageReset()
		{
			QuestionDuration = 0f;
			for (int i = 0; i < LinkingAnswers.Count; i++)
			{
				global::KnowledgeIsPower.LinkingMessages.ReturnMember(LinkingAnswers[i]);
			}
			LinkingAnswers.Clear();
		}

		[global::System.Serializable]
		public class LinkingAnswer : object, global::Wish.Core.IPoolItem
		{
			public string DisplayText;
			public string AnswerID;
			public int MatchIndex;
			public global::KnowledgeIsPower.QuestionManager.ChallengeDirection Direction;
			public LinkingAnswer()
			{
				DisplayText = string.Empty;
				AnswerID = string.Empty;
				MatchIndex = -1;
			}

			public void Reset()
			{
				DisplayText = string.Empty;
				AnswerID = string.Empty;
				MatchIndex = -1;
				Direction = (global::KnowledgeIsPower.QuestionManager.ChallengeDirection)0;
			}
		}
	}
}
