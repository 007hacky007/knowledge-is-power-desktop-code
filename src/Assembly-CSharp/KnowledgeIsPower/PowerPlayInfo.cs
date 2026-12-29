namespace KnowledgeIsPower
{
	[global::System.Serializable]
	public class PowerPlayInfo : object
	{
		[global::UnityEngine.SerializeField]
		private global::KnowledgeIsPower.PowerPlay.PowerType m_powerPlay;
		[global::UnityEngine.SerializeField]
		private global::KnowledgeIsPower.PowerPlay.PowerTarget m_powerPlayTarget;
		public PowerPlayInfo()
		{
			m_powerPlay = global::KnowledgeIsPower.PowerPlay.PowerType.kInvalid;
			m_powerPlayTarget = global::KnowledgeIsPower.PowerPlay.PowerTarget.kAny;
		}

		public void UpdatePowerplayId()
		{
			PowerPlayId = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.PowerPlayManager>.Instance.GetPowerPlayIDByTypeAndTarget(m_powerPlay, m_powerPlayTarget);
		}

		public global::KnowledgeIsPower.PowerPlay.PowerType PowerPlay
		{
			get
			{
				return m_powerPlay;
			}
		}

		public global::KnowledgeIsPower.PowerPlay.PowerTarget PowerPlayTarget
		{
			get
			{
				return m_powerPlayTarget;
			}
			set
			{
				m_powerPlayTarget = value;
				PowerPlayId = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.PowerPlayManager>.Instance.GetPowerPlayIDByTypeAndTarget(m_powerPlay, m_powerPlayTarget);
			}
		}

		public int PowerPlayId { get; set; }
	}
}
