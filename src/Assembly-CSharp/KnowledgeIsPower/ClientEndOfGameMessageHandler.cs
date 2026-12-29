namespace KnowledgeIsPower
{
	public class ClientEndOfGameMessageHandler : object, global::IJSONHandler
	{
		private static int s_EndOfGameFactCount = -1;
		public ClientEndOfGameMessageHandler() { }
		public bool HandleJSON(global::System.Type messageType, string json, string senderPlayerUID)
		{
			return global::JSONReceive.TryHandle<global::KnowledgeIsPower.ClientEndOfGameFactCount>(messageType, json, HandleClientEndOfGameFactCountMessage, senderPlayerUID);
		}

		private void HandleClientEndOfGameFactCountMessage(global::KnowledgeIsPower.ClientEndOfGameFactCount message, string senderPlayerUID)
		{
			s_EndOfGameFactCount = message.FactCount;
		}

		public static int EndOfGameFactCount
		{
			get
			{
				return s_EndOfGameFactCount;
			}
		}
	}
}
