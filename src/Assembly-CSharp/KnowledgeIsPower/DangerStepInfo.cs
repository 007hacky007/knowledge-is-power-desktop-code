namespace KnowledgeIsPower
{
	[global::System.Serializable]
	public class DangerStepInfo : object
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject m_dangerStepObject;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject m_nonDangerStepObject;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject m_facade;
		public DangerStepInfo()
		{
		}
		public global::UnityEngine.GameObject DangerStepObject
		{
			get
			{
				return m_dangerStepObject;
			}
		}
		public global::UnityEngine.GameObject NonDangerStepObject
		{
			get
			{
				return m_nonDangerStepObject;
			}
		}
		public global::UnityEngine.GameObject Facade
		{
			get
			{
				return m_facade;
			}
		}
	}
}
