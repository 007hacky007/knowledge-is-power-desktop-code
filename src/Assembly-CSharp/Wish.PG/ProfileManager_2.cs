namespace Wish.PG
{
	[global::System.Serializable]
	public abstract class ProfileManager<ONLINEMSGTYPE, MSGTYPE> : object, global::Wish.PG.IProfileManager, global::IJSONHandler where ONLINEMSGTYPE : global::JSONMessage, global::Wish.PG.ClientJoinRequestManager.IUniquelyIdentified, global::IValidatable, new() where MSGTYPE : global::JSONMessage, global::IValidatable, new()
	{
		private global::System.Collections.Generic.List<ONLINEMSGTYPE> m_pendingClientPlayerProfileMessages;
		private global::System.Collections.Generic.List<ONLINEMSGTYPE> m_pendingOnlineClientPlayerProfileMessages;
		private global::Wish.Core.TypeFactory m_factory;
		public ProfileManager()
		{
			m_pendingClientPlayerProfileMessages = new global::System.Collections.Generic.List<ONLINEMSGTYPE>();
			m_pendingOnlineClientPlayerProfileMessages = new global::System.Collections.Generic.List<ONLINEMSGTYPE>();
			m_factory = new global::Wish.Core.TypeFactory();
			m_factory.AddPool<ONLINEMSGTYPE>(6);
		}
		protected abstract void CopyProfileData(ONLINEMSGTYPE srcOnlineMessage, ONLINEMSGTYPE dstMessage);
		protected abstract void CopyProfileData(MSGTYPE srcMessage, string clientUID, ONLINEMSGTYPE dstMessage);
		protected abstract void ProcessProfile(ONLINEMSGTYPE profileData);
		protected abstract void SendOnlineClientPlayerProfileMessageToAll(ONLINEMSGTYPE srcMsg);
		protected abstract void Do_SendClientProfileToPeerServer(string clientUID, string serverUID);
		public bool HandleJSON(global::System.Type messageType, string json, string senderPlayerUID)
		{
			if (!global::JSONReceive.TryHandle<MSGTYPE>(messageType, json, HandleClientPlayerProfileMessage, senderPlayerUID))
			{
				return global::JSONReceive.TryHandle<ONLINEMSGTYPE>(messageType, json, HandleOnlineClientPlayerProfileMessage, senderPlayerUID);
			}
			return true;
		}
		private void HandleOnlineClientPlayerProfileMessage(ONLINEMSGTYPE msg, string senderPlayerUID)
		{
			global::Wish.PG.ClientJoinRequestManager.RemoveItem<ONLINEMSGTYPE>(msg.GetUID(), m_pendingOnlineClientPlayerProfileMessages, m_factory);
			global::Wish.PG.ClientJoinRequestManager.RemoveItem<ONLINEMSGTYPE>(msg.GetUID(), m_pendingClientPlayerProfileMessages, m_factory);
			ONLINEMSGTYPE member = m_factory.GetMember<ONLINEMSGTYPE>();
			CopyProfileData(msg, member);
			m_pendingOnlineClientPlayerProfileMessages.Add(member);
		}
		private void HandleClientPlayerProfileMessage(MSGTYPE msg, string senderPlayerUID)
		{
			global::Wish.PG.ClientJoinRequestManager.RemoveItem<ONLINEMSGTYPE>(senderPlayerUID, m_pendingOnlineClientPlayerProfileMessages, m_factory);
			global::Wish.PG.ClientJoinRequestManager.RemoveItem<ONLINEMSGTYPE>(senderPlayerUID, m_pendingClientPlayerProfileMessages, m_factory);
			ONLINEMSGTYPE member = m_factory.GetMember<ONLINEMSGTYPE>();
			CopyProfileData(msg, senderPlayerUID, member);
			m_pendingClientPlayerProfileMessages.Add(member);
		}
		private void ProcessClientPlayerProfile(ONLINEMSGTYPE profileData, bool forwardToPeerServers)
		{
			ProcessProfile(profileData);
			if (forwardToPeerServers)
			{
				SendOnlineClientPlayerProfileMessageToAll(profileData);
			}
		}
		public void Remove(string uid)
		{
			RemovePendingMessage(uid);
			global::Wish.PG.ClientJoinRequestManager.RemoveItem<ONLINEMSGTYPE>(uid, m_pendingOnlineClientPlayerProfileMessages, m_factory);
		}
		public void RemovePendingMessage(string uid)
		{
			global::Wish.PG.ClientJoinRequestManager.RemoveItem<ONLINEMSGTYPE>(uid, m_pendingClientPlayerProfileMessages, m_factory);
		}
		public void RecycleOnlineMessages()
		{
			m_factory.RecycleAll<ONLINEMSGTYPE>(m_pendingOnlineClientPlayerProfileMessages);
		}
		public bool ProcessProfileMessages()
		{
			bool flag = ProcessClientPlayerProfileMessages(m_pendingClientPlayerProfileMessages, true);
			bool flag2 = ProcessClientPlayerProfileMessages(m_pendingOnlineClientPlayerProfileMessages, global::OnlineLookup.Manager.IsHost);
			return flag2 | flag;
		}
		private bool ProcessClientPlayerProfileMessages(global::System.Collections.Generic.List<ONLINEMSGTYPE> inoutProfileMessages, bool forwardToPeerServers)
		{
			bool result = false;
			for (int i = inoutProfileMessages.Count; i > 0; )
			{
				i--;
				global::Wish.PG.Client client = global::Wish.PG.IClients_ExtensionMethods.GetClient(global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance, inoutProfileMessages[i].GetUID());
				if (client != null)
				{
					ProcessClientPlayerProfile(inoutProfileMessages[i], forwardToPeerServers);
					m_factory.ReturnMember(inoutProfileMessages[i]);
					inoutProfileMessages.RemoveAt(i);
					result = true;
				}
			}
			return result;
		}
		public bool GetAnyPending()
		{
			return m_pendingClientPlayerProfileMessages.Count > 0 || m_pendingOnlineClientPlayerProfileMessages.Count > 0;
		}
		public void RemovePendingMessagesForUnknownClients()
		{
			if (!global::Wish.Core.Singleton<global::PlayerNetworkManager>.Instance.GetAllowPlayersToChange())
			{
				for (int i = m_pendingClientPlayerProfileMessages.Count; i > 0; )
				{
					i--;
					global::Wish.PG.Client client = global::Wish.PG.IClients_ExtensionMethods.GetClient(global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance, m_pendingClientPlayerProfileMessages[i].GetUID());
					if (client == null)
					{
						m_factory.ReturnMember(m_pendingClientPlayerProfileMessages[i]);
						m_pendingClientPlayerProfileMessages.RemoveAt(i);
					}
				}
				for (int i = m_pendingOnlineClientPlayerProfileMessages.Count; i > 0; )
				{
					i--;
					global::Wish.PG.Client client = global::Wish.PG.IClients_ExtensionMethods.GetClient(global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance, m_pendingOnlineClientPlayerProfileMessages[i].GetUID());
					if (client == null)
					{
						m_factory.ReturnMember(m_pendingOnlineClientPlayerProfileMessages[i]);
						m_pendingOnlineClientPlayerProfileMessages.RemoveAt(i);
					}
				}
			}
		}
		public void SendAllClientProfilesToNewGuest(string guestUID)
		{
			if (global::Wish.Core.Singleton<global::PlayerNetworkManager>.Instance.GetAllowPlayersToChange())
			{
				global::Wish.PG.Clients clients = global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance;
				int count = clients.GetCount();
				for (int n = 0; n < count; n++)
				{
					global::Wish.PG.Client nth = global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance.GetNthClient(n);
					int playerID = ((nth.netProperties != null) ? nth.netProperties.ID : (-1));
					global::Wish.PG.Client client = global::Wish.PG.IClients_ExtensionMethods.GetClient(global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance, playerID);
					if (!global::Wish.Core.Singleton<global::Wish.PG.ClientJoinRequestManager>.Instance.GetIsClientExpectedToLeave(client.UID))
					{
						SendClientProfileToPeerServer(client.UID, guestUID);
					}
				}
			}
		}
		public void SendClientProfileToPeerServer(string clientUID, string peerUID)
		{
			Do_SendClientProfileToPeerServer(clientUID, peerUID);
		}
	}
}
