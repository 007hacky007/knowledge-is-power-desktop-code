namespace KnowledgeIsPower
{
	[global::System.Serializable]
	public class ClientRequestAvatarMessage : global::JSONMessage, global::IValidatable
	{
		public string RequestID;
		public string AvatarID;
		public bool Request;
		public ClientRequestAvatarMessage()
		{
			RequestID = string.Empty;
			AvatarID = string.Empty;
			TypeString = GetType().ToString(); // KIP-VERIFY: original called Object.GetType then virtual slot 3 (ToString) on the result
		}

		public bool GetIsValid()
		{
			if (string.Equals(RequestID, string.Empty))
			{
				return false;
			}
			return !string.Equals(AvatarID, string.Empty);
		}

		protected override void MessageReset()
		{
			RequestID = string.Empty;
			AvatarID = string.Empty;
		}
	}
}
