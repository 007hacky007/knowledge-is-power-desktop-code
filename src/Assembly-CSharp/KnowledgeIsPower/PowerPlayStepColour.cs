namespace KnowledgeIsPower
{
	[global::System.Serializable]
	public class PowerPlayStepColour : object
	{
		[global::UnityEngine.SerializeField]
		private global::KnowledgeIsPower.PowerPlay.PowerType m_powerplayType;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color m_stepColour;
		public PowerPlayStepColour()
		{
			m_powerplayType = (global::KnowledgeIsPower.PowerPlay.PowerType)(-1);
			m_stepColour = new global::UnityEngine.Color(1f, 1f, 1f, 1f);
		}
		public global::KnowledgeIsPower.PowerPlay.PowerType PowerplayType
		{
			get
			{
				return m_powerplayType;
			}
		}
		public global::UnityEngine.Color StepColour
		{
			get
			{
				return m_stepColour;
			}
		}
	}
}
