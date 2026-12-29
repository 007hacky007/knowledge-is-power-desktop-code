namespace KnowledgeIsPower
{
	[global::System.Serializable]
	public class TwoPlayerScoreInfo : object
	{
		[global::UnityEngine.SerializeField]
		private int m_stepsMoved;
		[global::UnityEngine.SerializeField]
		private float m_maxTime;
		public TwoPlayerScoreInfo()
		{
		}
		public int StepsMoved
		{
			get
			{
				return m_stepsMoved;
			}
		}
		public float MaxTime
		{
			get
			{
				return m_maxTime;
			}
		}
	}
}
