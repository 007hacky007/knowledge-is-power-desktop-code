namespace KnowledgeIsPower
{
	[global::System.Serializable]
	public class ClientCategorySelectChoice : global::JSONMessage, global::IValidatable
	{
		public int ChosenCategoryIndex;
		public ClientCategorySelectChoice()
		{
			ChosenCategoryIndex = -1;
			TypeString = GetType().ToString(); // KIP-VERIFY: original called Object.GetType then virtual slot 3 (ToString) on the result
		}

		public bool GetIsValid()
		{
			return -2 < ChosenCategoryIndex;
		}

		protected override void MessageReset()
		{
			ChosenCategoryIndex = -1;
		}
	}
}
