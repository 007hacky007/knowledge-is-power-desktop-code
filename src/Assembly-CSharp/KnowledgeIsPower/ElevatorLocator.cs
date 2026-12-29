namespace KnowledgeIsPower
{
	[global::System.Serializable]
	public class ElevatorLocator : object
	{
		private global::UnityEngine.Transform m_StartTransform;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform m_IntermediateTransform;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform m_EndTransform;
		public ElevatorLocator()
		{
		}
		public global::UnityEngine.Transform StartTransform
		{
			get
			{
				return m_StartTransform;
			}
			set
			{
				m_StartTransform = value;
			}
		}
		public global::UnityEngine.Transform IntermediateTransform
		{
			get
			{
				return m_IntermediateTransform;
			}
		}
		public global::UnityEngine.Transform EndTransform
		{
			get
			{
				return m_EndTransform;
			}
		}
	}
}
