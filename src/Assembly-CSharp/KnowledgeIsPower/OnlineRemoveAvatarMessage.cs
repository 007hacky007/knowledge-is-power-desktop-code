namespace KnowledgeIsPower
{
	[global::System.Serializable]
	public class OnlineRemoveAvatarMessage : global::JSONMessage, global::IValidatable, global::Wish.PG.ClientJoinRequestManager.IUniquelyIdentified
	{
		public string ClientUID;
		public string AvatarID;
		public OnlineRemoveAvatarMessage()
		{
			ClientUID = string.Empty;
			AvatarID = string.Empty;
			TypeString = GetType().ToString(); // KIP-VERIFY: original called Object.GetType then virtual slot 3 (ToString) on the result
		}

		public bool GetIsValid()
		{
			if (ClientUID.Length < 1)
			{
				return false;
			}
			return 0 < AvatarID.Length;
		}

		public string GetUID()
		{
			return ClientUID;
		}

		protected override void MessageReset()
		{
			ClientUID = string.Empty;
			AvatarID = string.Empty;
		}
	}
}
