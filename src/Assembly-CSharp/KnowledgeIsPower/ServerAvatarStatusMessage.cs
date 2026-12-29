namespace KnowledgeIsPower
{
	[global::System.Serializable]
	public class ServerAvatarStatusMessage : global::JSONMessage, global::IValidatable
	{
		public string AvatarID;
		public bool Available;
		public ServerAvatarStatusMessage()
		{
			AvatarID = string.Empty;
			TypeString = GetType().ToString(); // KIP-VERIFY: original called Object.GetType then virtual slot 3 (ToString) on the result
		}

		public bool GetIsValid()
		{
			return !string.Equals(AvatarID, string.Empty);
		}

		protected override void MessageReset()
		{
			AvatarID = string.Empty;
		}
	}
}
