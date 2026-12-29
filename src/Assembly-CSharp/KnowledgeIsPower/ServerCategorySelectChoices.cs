namespace KnowledgeIsPower
{
	[global::System.Serializable]
	public class ServerCategorySelectChoices : global::JSONMessage, global::IValidatable
	{
		public global::System.Collections.Generic.List<global::KnowledgeIsPower.ServerCategorySelectChoices.CategorySelectPair> CategoryChoices;
		public global::UnityEngine.Color BackgroundTint;
		public global::UnityEngine.Color PrimaryTint;
		public global::UnityEngine.Color SecondaryTint;
		public ServerCategorySelectChoices()
		{
			CategoryChoices = new global::System.Collections.Generic.List<global::KnowledgeIsPower.ServerCategorySelectChoices.CategorySelectPair>();
			BackgroundTint = new global::UnityEngine.Color(0f, 0f, 0f, 1f);
			PrimaryTint = new global::UnityEngine.Color(0f, 0f, 0f, 1f);
			SecondaryTint = new global::UnityEngine.Color(0f, 0f, 0f, 1f);
			TypeString = GetType().ToString(); // KIP-VERIFY: original called Object.GetType then virtual slot 3 (ToString) on the result
		}

		public bool GetIsValid()
		{
			return 0 < CategoryChoices.Count;
		}

		protected override void MessageReset()
		{
			for (int i = 0; i < CategoryChoices.Count; i++)
			{
				global::KnowledgeIsPower.CategorySelectMessages.ReturnMember(CategoryChoices[i]);
			}
			CategoryChoices.Clear();
			BackgroundTint = new global::UnityEngine.Color(0f, 0f, 0f, 1f);
			PrimaryTint = new global::UnityEngine.Color(0f, 0f, 0f, 1f);
			SecondaryTint = new global::UnityEngine.Color(0f, 0f, 0f, 1f);
		}

		[global::System.Serializable]
		public class CategorySelectPair : object, global::Wish.Core.IPoolItem
		{
			public string DisplayText;
			public global::UnityEngine.Color Colour;
			public int DoorIndex;
			public global::KnowledgeIsPower.QuestionManager.CategorySelectType ChoiceType;
			public CategorySelectPair()
			{
				DisplayText = string.Empty;
				Colour = new global::UnityEngine.Color(1f, 1f, 1f, 1f);
				ChoiceType = (global::KnowledgeIsPower.QuestionManager.CategorySelectType)(-1);
			}

			public void Reset()
			{
				DisplayText = string.Empty;
				Colour = new global::UnityEngine.Color(1f, 1f, 1f, 1f);
				DoorIndex = 0;
				ChoiceType = (global::KnowledgeIsPower.QuestionManager.CategorySelectType)(-1);
			}
		}
	}
}
