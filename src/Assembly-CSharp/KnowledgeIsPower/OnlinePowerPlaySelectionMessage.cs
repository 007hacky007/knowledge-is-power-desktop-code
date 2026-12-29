namespace KnowledgeIsPower
{
	[global::System.Serializable]
	public class OnlinePowerPlaySelectionMessage : global::JSONMessage, global::IValidatable
	{
		public string ClientUID;
		public global::System.Collections.Generic.List<int> Slots;
		public global::System.Collections.Generic.List<int> PowerPlayIDs;
		public global::System.Collections.Generic.List<bool> NewFlags;
		public OnlinePowerPlaySelectionMessage()
		{
			ClientUID = string.Empty;
			Slots = new global::System.Collections.Generic.List<int>(3);
			PowerPlayIDs = new global::System.Collections.Generic.List<int>(3);
			NewFlags = new global::System.Collections.Generic.List<bool>(3);
			TypeString = GetType().ToString(); // KIP-VERIFY: original called Object.GetType then virtual slot 3 (ToString) on the result
		}

		public bool GetIsValid()
		{
			if (Slots.Count == PowerPlayIDs.Count)
			{
				return Slots.Count == NewFlags.Count;
			}
			return false;
		}

		protected override void MessageReset()
		{
			Slots.Clear();
			PowerPlayIDs.Clear();
			NewFlags.Clear();
		}
	}
}
