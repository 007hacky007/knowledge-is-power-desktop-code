namespace KnowledgeIsPower
{
	[global::System.Serializable]
	public class ClientStopCategorySelectOverrideResponse : global::JSONMessage, global::IValidatable
	{
		public bool OverrideSent;
		public ClientStopCategorySelectOverrideResponse()
		{
			TypeString = GetType().ToString(); // KIP-VERIFY: original called Object.GetType then virtual slot 3 (ToString) on the result
		}
		public bool GetIsValid()
		{
			return true;
		}
		protected override void MessageReset()
		{
			OverrideSent = false;
		}
	}
}
