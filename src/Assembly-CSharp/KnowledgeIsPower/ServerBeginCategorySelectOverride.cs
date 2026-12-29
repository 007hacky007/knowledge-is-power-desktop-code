namespace KnowledgeIsPower
{
	[global::System.Serializable]
	public class ServerBeginCategorySelectOverride : global::JSONMessage, global::IValidatable
	{
		public float DurationSeconds;
		public string InitialCategorySelectChoice;
		public int DoorIndex;
		public ServerBeginCategorySelectOverride()
		{
			DurationSeconds = -1f;
			InitialCategorySelectChoice = string.Empty;
			DoorIndex = -1;
			TypeString = GetType().ToString(); // KIP-VERIFY: original called Object.GetType then virtual slot 3 (ToString) on the result
		}

		public bool GetIsValid()
		{
			if (DurationSeconds != -1f)
			{
				if (string.Equals(InitialCategorySelectChoice, string.Empty))
				{
					return false;
				}
				return DoorIndex != -1;
			}
			return false;
		}

		protected override void MessageReset()
		{
			DurationSeconds = -1f;
			InitialCategorySelectChoice = string.Empty;
			DoorIndex = -1;
		}
	}
}
