namespace KnowledgeIsPower
{
	[global::System.Serializable]
	public class ClientEndOfGameFactCount : global::JSONMessage, global::IValidatable
	{
		public int FactCount;
		public ClientEndOfGameFactCount()
		{
			FactCount = -1;
			TypeString = GetType().ToString(); // KIP-VERIFY: original called Object.GetType then virtual slot 3 (ToString) on the result
		}

		public bool GetIsValid()
		{
			return -1 < FactCount;
		}

		protected override void MessageReset()
		{
			FactCount = -1;
		}
	}
}
