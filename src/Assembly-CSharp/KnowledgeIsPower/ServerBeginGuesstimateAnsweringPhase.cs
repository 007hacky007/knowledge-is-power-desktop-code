namespace KnowledgeIsPower
{
	[global::System.Serializable]
	public class ServerBeginGuesstimateAnsweringPhase : global::JSONMessage, global::IValidatable
	{
		public string QuestionID;
		public string QuestionText;
		public float QuestionDuration;
		public float MinimumValue;
		public float MaximumValue;
		public float CorrectValue;
		public float Interval;
		public string Unit;
		public string GUQData;
		public global::System.Collections.Generic.List<global::KnowledgeIsPower.ServerBeginGuesstimateAnsweringPhase.ResourceMapping> ResourceMap;
		public ServerBeginGuesstimateAnsweringPhase()
		{
			QuestionID = string.Empty;
			QuestionText = string.Empty;
			Unit = string.Empty;
			GUQData = string.Empty;
			ResourceMap = new global::System.Collections.Generic.List<global::KnowledgeIsPower.ServerBeginGuesstimateAnsweringPhase.ResourceMapping>(global::KnowledgeIsPower.GuesstimateQuestionSet.GuesstimateQuestion.s_MaxResources);
			TypeString = GetType().ToString(); // KIP-VERIFY: original called Object.GetType then virtual slot 3 (ToString) on the result
		}

		public bool GetIsValid()
		{
			if (!string.Equals(QuestionID, string.Empty) && !string.Equals(QuestionText, string.Empty) && 0f < QuestionDuration && MinimumValue < MaximumValue)
			{
				if (MaximumValue < CorrectValue)
				{
					return false;
				}
				if (CorrectValue < MinimumValue)
				{
					return false;
				}
				if (Interval != 0f)
				{
					return !string.Equals(Unit, string.Empty);
				}
			}
			return false;
		}

		protected override void MessageReset()
		{
			QuestionID = string.Empty;
			QuestionText = string.Empty;
			QuestionDuration = 0f;
			MinimumValue = 0f;
			MaximumValue = 0f;
			CorrectValue = 0f;
			Interval = 0f;
			Unit = string.Empty;
			GUQData = string.Empty;
			for (int i = 0; i < ResourceMap.Count; i++)
			{
				global::KnowledgeIsPower.GuesstimateMessages.ReturnMember(ResourceMap[i]);
			}
			ResourceMap.Clear();
		}

		[global::System.Serializable]
		public class ResourceMapping : object, global::Wish.Core.IPoolItem
		{
			public string Name;
			public string GUID;
			public ResourceMapping()
			{
				Name = string.Empty;
				GUID = string.Empty;
			}

			public void Reset()
			{
				Name = string.Empty;
				GUID = string.Empty;
			}
		}
	}
}
