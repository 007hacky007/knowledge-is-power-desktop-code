namespace KnowledgeIsPower
{
	[global::System.Serializable]
	public class ServerCategorySelectOverrideSuccess : global::JSONMessage, global::IValidatable
	{
		public bool CategorySelectOverrideSuccess;
		public string CategorySelectOverridePlayerName;
		public ServerCategorySelectOverrideSuccess()
		{
			CategorySelectOverridePlayerName = string.Empty;
			TypeString = GetType().ToString(); // KIP-VERIFY: original called Object.GetType then virtual slot 3 (ToString) on the result
		}

		public bool GetIsValid()
		{
			return !string.Equals(CategorySelectOverridePlayerName, string.Empty);
		}

		protected override void MessageReset()
		{
			CategorySelectOverrideSuccess = false;
			CategorySelectOverridePlayerName = string.Empty;
		}
	}
}
