namespace KnowledgeIsPower
{
	[global::System.Serializable]
	public class OnlineCurrentChoicesMessage : global::JSONMessage, global::IValidatable
	{
		public static global::Wish.Core.TypeFactory Factory;
		public global::System.Collections.Generic.List<global::KnowledgeIsPower.QuestionManager.CurrentChoiceIdentifier> IDs;
		public OnlineCurrentChoicesMessage()
		{
			IDs = new global::System.Collections.Generic.List<global::KnowledgeIsPower.QuestionManager.CurrentChoiceIdentifier>();
			TypeString = GetType().ToString(); // KIP-VERIFY: original called Object.GetType then virtual slot 3 (ToString) on the result
			if (Factory == null)
			{
				Factory = new global::Wish.Core.TypeFactory();
				Factory.AddPool<global::KnowledgeIsPower.QuestionManager.CurrentChoiceIdentifier>(4);
			}
		}

		public bool GetIsValid()
		{
			return 0 < IDs.Count;
		}

		protected override void MessageReset()
		{
			for (int i = 0; i < IDs.Count; i++)
			{
				Factory.ReturnMember(IDs[i]);
			}
			IDs.Clear();
		}
	}
}
