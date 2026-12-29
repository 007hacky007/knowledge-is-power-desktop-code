namespace KnowledgeIsPower
{
	[global::System.Serializable]
	public class OnlineClientAvatarRequestMessage : global::JSONMessage, global::IValidatable, global::Wish.PG.ClientJoinRequestManager.IUniquelyIdentified
	{
		public string ClientUID;
		public string RequestID;
		public string AvatarID;
		public bool Request;
		public OnlineClientAvatarRequestMessage()
		{
			ClientUID = string.Empty;
			RequestID = string.Empty;
			AvatarID = string.Empty;
			TypeString = GetType().ToString(); // KIP-VERIFY: original called Object.GetType then virtual slot 3 (ToString) on the result
		}

		public bool GetIsValid()
		{
			return 0 < ClientUID.Length;
		}

		public string GetUID()
		{
			return ClientUID;
		}

		protected override void MessageReset()
		{
			ClientUID = string.Empty;
			RequestID = string.Empty;
			AvatarID = string.Empty;
			Request = false;
		}
	}
}
