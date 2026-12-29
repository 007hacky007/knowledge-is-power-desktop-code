namespace KnowledgeIsPower
{
	[global::System.Serializable]
	public class ServerRequestPowerPlayChoice : global::JSONMessage, global::IValidatable
	{
		public ServerRequestPowerPlayChoice()
		{
			TypeString = GetType().ToString(); // KIP-VERIFY: original called Object.GetType then virtual slot 3 (ToString) on the result
		}
		public bool GetIsValid()
		{
			return true;
		}
		protected override void MessageReset()
		{
		}
	}
}
