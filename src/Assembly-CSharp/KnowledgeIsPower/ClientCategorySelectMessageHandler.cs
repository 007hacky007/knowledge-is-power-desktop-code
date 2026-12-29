namespace KnowledgeIsPower
{
	public class ClientCategorySelectMessageHandler : object, global::IJSONHandler
	{
		public ClientCategorySelectMessageHandler() { }
		public bool HandleJSON(global::System.Type messageType, string json, string senderPlayerUID)
		{
			return _onlineJSONReceive.TryHandleClientMsgAndRelay<global::KnowledgeIsPower.ClientCategorySelectChoice>(messageType, json, HandleClientCategorySelectChoiceMessage, senderPlayerUID)
				|| _onlineJSONReceive.TryHandleClientMsgAndRelay<global::KnowledgeIsPower.ClientCategorySelectOverride>(messageType, json, HandleClientCategorySelectOverrideMessage, senderPlayerUID)
				|| _onlineJSONReceive.TryHandleClientMsgAndRelay<global::KnowledgeIsPower.ClientStopCategorySelectOverrideResponse>(messageType, json, HandleClientCategorySelectOverrideMessage, senderPlayerUID);
		}
		private void HandleClientCategorySelectChoiceMessage(global::KnowledgeIsPower.ClientCategorySelectChoice message, string senderPlayerUID)
		{
			global::UnityEngine.Debug.Log("Player category selection received: " + senderPlayerUID + ", " + senderPlayerUID + ", " + message.ChosenCategoryIndex);
			global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.KIPPlayerManager>.Instance.SetCategorySelection(senderPlayerUID, message.ChosenCategoryIndex);
		}
		private void HandleClientCategorySelectOverrideMessage(global::KnowledgeIsPower.ClientCategorySelectOverride message, string senderPlayerUID)
		{
			global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.KIPPlayerManager>.Instance.SetCategorySelectionOverride(senderPlayerUID, 1, message.DurationSeconds);
		}
		private void HandleClientCategorySelectOverrideMessage(global::KnowledgeIsPower.ClientStopCategorySelectOverrideResponse message, string senderPlayerUID)
		{
			if (!message.OverrideSent)
			{
				global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.KIPPlayerManager>.Instance.SetCategorySelectionOverride(senderPlayerUID, -1, -1f);
			}
		}
		public global::OnlineJSONReceive _onlineJSONReceive { private get; set; }
	}
}
