namespace KnowledgeIsPower
{
	[global::System.Serializable]
	public class OnlineChosenContentMessage : global::JSONMessage, global::IValidatable
	{
		public global::KnowledgeIsPower.QuestionManager.CurrentChoiceIdentifier ID;
		public bool Majority;
		public bool Unanimous;
		public OnlineChosenContentMessage()
		{
			ID = new global::KnowledgeIsPower.QuestionManager.CurrentChoiceIdentifier();
			TypeString = GetType().ToString(); // KIP-VERIFY: original called Object.GetType then virtual slot 3 (ToString) on the result
		}

		public bool GetIsValid()
		{
			if (string.IsNullOrEmpty(ID.MetaCategoryName) && string.IsNullOrEmpty(ID.CategoryNodeName))
			{
				return !string.IsNullOrEmpty(ID.NextQuestionID);
			}
			return true;
		}

		protected override void MessageReset()
		{
			ID.Reset();
			Majority = false;
			Unanimous = false;
		}
	}
}
