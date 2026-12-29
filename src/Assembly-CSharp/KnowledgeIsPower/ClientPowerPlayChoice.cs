namespace KnowledgeIsPower
{
	[global::System.Serializable]
	public class ClientPowerPlayChoice : global::JSONMessage, global::IValidatable
	{
		public int PowerPlaySlotIndex;
		public global::System.Collections.Generic.List<int> TargetSlotIndex;
		public ClientPowerPlayChoice()
		{
			PowerPlaySlotIndex = -1;
			TargetSlotIndex = new global::System.Collections.Generic.List<int>();
			TypeString = GetType().ToString(); // KIP-VERIFY: original called Object.GetType then virtual slot 3 (ToString) on the result
		}

		public bool GetIsValid()
		{
			return -2 < PowerPlaySlotIndex;
		}

		protected override void MessageReset()
		{
			PowerPlaySlotIndex = -1;
			TargetSlotIndex = new global::System.Collections.Generic.List<int>();
		}
	}
}
