namespace KnowledgeIsPower
{
	[global::System.Serializable]
	public class OnlineClientAvatarRequestStatusMessage : global::JSONMessage, global::IValidatable, global::Wish.PG.ClientJoinRequestManager.IUniquelyIdentified
	{
		public string ClientUID;
		public OnlineClientAvatarRequestStatusMessage()
		{
			ClientUID = string.Empty;
			TypeString = GetType().ToString(); // KIP-VERIFY: original called Object.GetType then virtual slot 3 (ToString) on the result
		}

		public string GetUID()
		{
			return ClientUID;
		}

		public bool GetIsValid()
		{
			return 0 < ClientUID.Length;
		}

		protected override void MessageReset()
		{
			ClientUID = string.Empty;
		}
	}
}
