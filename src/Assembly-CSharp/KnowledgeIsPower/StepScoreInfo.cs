namespace KnowledgeIsPower
{
	[global::System.Serializable]
	public class StepScoreInfo : object
	{
		[global::UnityEngine.SerializeField]
		private int m_scoreAmount;
		public StepScoreInfo()
		{
		}
		public int ScoreAmount
		{
			get
			{
				return m_scoreAmount;
			}
		}
	}
}
