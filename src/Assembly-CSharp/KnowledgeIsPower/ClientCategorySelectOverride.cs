namespace KnowledgeIsPower
{
	[global::System.Serializable]
	public class ClientCategorySelectOverride : global::JSONMessage, global::IValidatable
	{
		public float DurationSeconds;
		public ClientCategorySelectOverride()
		{
			DurationSeconds = -1f;
			TypeString = GetType().ToString(); // KIP-VERIFY: original called Object.GetType then virtual slot 3 (ToString) on the result
		}

		public bool GetIsValid()
		{
			return DurationSeconds != -1f;
		}

		protected override void MessageReset()
		{
			DurationSeconds = -1f;
		}
	}
}
