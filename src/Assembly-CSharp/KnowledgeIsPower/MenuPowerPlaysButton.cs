namespace KnowledgeIsPower
{
	public class MenuPowerPlaysButton : global::MenuObject
	{
		public string m_ObjectName;
		private bool m_PowerPlaysOn;
		private bool m_initialised;
		private bool m_PrevState;
		public MenuPowerPlaysButton()
		{
			m_ObjectName = string.Empty;
			m_PowerPlaysOn = true;
			m_PrevState = true;
		}
		private void SetLabel()
		{
			if (MenuObjectSubHeaders.Count > 0)
			{
				MenuObjectSubHeaders[0] = (m_PowerPlaysOn ? "PowerPlays Enabled" : "PowerPlays Disabled");
			}
			MenuObjectName = global::Localisation.GetString(m_ObjectName);
			global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.PowerPlayManager>.Instance.PowerPlayState = global::KnowledgeIsPower.PowerPlayManager.PowerPlayUsage.kSkipFirstQuestion;
		}
		private void Update()
		{
			bool flag = Active(); // KIP-VERIFY: Active() body inlined in Update (identical IsOnlineGameActive/IsHost logic, interface slots 0x12/0x13)
			if (!m_initialised)
			{
				m_PrevState = flag;
			}
			if (m_PrevState != flag)
			{
				global::KnowledgeIsPower.Singleton<global::MenuDisplay>.Instance.RefreshMenuObjects(true);
				m_PrevState = flag;
			}
			if (!m_initialised && global::KnowledgeIsPower.Singleton<global::GameMemorySave>.Instance.initialised)
			{
				SetLabel();
				m_initialised = true;
			}
		}
		public override void Triggered()
		{
			m_PowerPlaysOn = !m_PowerPlaysOn;
			global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.PowerPlayManager>.Instance.PowerPlayState = (global::KnowledgeIsPower.PowerPlayManager.PowerPlayUsage)(m_PowerPlaysOn ? 1 : 0) + 1; // KIP-VERIFY: stored value is (m_PowerPlaysOn + 1): 2 when on (kSkipFirstQuestion), 1 when off (kOff)
			if (MenuObjectSubHeaders.Count > 0)
			{
				MenuObjectSubHeaders[0] = (m_PowerPlaysOn ? "PowerPlays Enabled" : "PowerPlays Disabled");
			}
			global::KnowledgeIsPower.Singleton<global::MenuDisplay>.Instance.RefreshCurrentMenuObject();
		}
		public override bool Active()
		{
			bool result = false;
			if (!global::KnowledgeIsPower.Singleton<global::PauseGame>.Instance.CanPause)
			{
				if (global::OnlineLookup.Manager.IsOnlineGameActive && global::OnlineLookup.Manager.IsHost)
				{
					return true;
				}
				result = !global::OnlineLookup.Manager.IsOnlineGameActive;
			}
			return result;
		}
	}
}
