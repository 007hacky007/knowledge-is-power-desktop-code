namespace KnowledgeIsPower
{
	public class FinalRoundData : global::UnityEngine.ScriptableObject
	{
		[global::UnityEngine.SerializeField]
		private global::KnowledgeIsPower.PowerPlayInfo[] m_powerPlayInfo;
		[global::UnityEngine.SerializeField]
		private global::KnowledgeIsPower.StepScoreInfo[] m_stepScores;
		[global::UnityEngine.SerializeField]
		private global::KnowledgeIsPower.TwoPlayerScoreInfo[] m_twoPlayerScores;
		[global::UnityEngine.SerializeField]
		private global::KnowledgeIsPower.PowerPlayStepColour[] m_powerplayStepColours;
		[global::UnityEngine.SerializeField]
		private bool m_repeat;
		[global::UnityEngine.SerializeField]
		private bool m_random;
		public FinalRoundData() { }
		public global::System.Collections.Generic.List<global::KnowledgeIsPower.PowerPlayInfo> GetPowerPlays(int totalSteps, global::System.Collections.Generic.List<global::KnowledgeIsPower.PowerPlayInfo> powerPlays) 
		{
			powerPlays.Clear();
			powerPlays.Capacity = totalSteps;
			for (int i = 0; i < totalSteps; i++)
			{
				int num = i;
				if (m_repeat)
				{
					num = i % m_powerPlayInfo.Length;
				}
				global::KnowledgeIsPower.PowerPlayInfo powerPlayInfo = m_powerPlayInfo[num];
				powerPlayInfo.UpdatePowerplayId();
				powerPlays.Add(powerPlayInfo);
			}
			if (m_random)
			{
				global::Wish.Core.Extensions.Shuffle(powerPlays);
			}
			return powerPlays;
		}
		public int GetStepForTime(float time)
		{
			int num = 1;
			for (int i = 0; i < m_twoPlayerScores.Length; i++)
			{
				global::KnowledgeIsPower.TwoPlayerScoreInfo twoPlayerScoreInfo = m_twoPlayerScores[i];
				if (time < twoPlayerScoreInfo.MaxTime && num < twoPlayerScoreInfo.StepsMoved)
				{
					num = twoPlayerScoreInfo.StepsMoved;
				}
			}
			return num;
		}
		public global::UnityEngine.Color GetStepColour(global::KnowledgeIsPower.PowerPlay.PowerType ppType)
		{
			for (int i = 0; i < m_powerplayStepColours.Length; i++)
			{
				global::KnowledgeIsPower.PowerPlayStepColour powerPlayStepColour = m_powerplayStepColours[i];
				if (powerPlayStepColour.PowerplayType == ppType)
				{
					return powerPlayStepColour.StepColour;
				}
			}
			return global::UnityEngine.Color.white;
		}
		public global::KnowledgeIsPower.StepScoreInfo[] StepScores
		{
			get
			{
				return m_stepScores;
			}
		}
		public global::KnowledgeIsPower.PowerPlayInfo[] PowerplayInfo
		{
			get
			{
				return m_powerPlayInfo;
			}
		}
	}
}
