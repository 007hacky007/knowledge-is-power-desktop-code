namespace KnowledgeIsPower
{
	public class ClientPowerPlayMessageHandler : object, global::IJSONHandler
	{
		public ClientPowerPlayMessageHandler() { }
		public bool HandleJSON(global::System.Type messageType, string json, string senderPlayerUID)
		{
			return _onlineJSONReceive.TryHandleClientMsgAndRelay<global::KnowledgeIsPower.ClientPowerPlayChoice>(messageType, json, HandleClientPowerPlayChoiceMessage, senderPlayerUID);
		}

		private void HandleClientPowerPlayChoiceMessage(global::KnowledgeIsPower.ClientPowerPlayChoice message, string senderPlayerUID)
		{
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			for (int i = 0; i < message.TargetSlotIndex.Count; i++)
			{
				list.Add(global::Wish.PG.IClients_ExtensionMethods.GetClientFromSlot(global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance, message.TargetSlotIndex[i]).UID);
			}
			global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.KIPPlayerManager>.Instance.UsePowerPlay(senderPlayerUID, message.PowerPlaySlotIndex, list);
		}

		public global::OnlineJSONReceive _onlineJSONReceive { private get; set; }
	}
}
