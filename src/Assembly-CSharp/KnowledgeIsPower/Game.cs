namespace KnowledgeIsPower
{
	public class Game : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private string m_GameName;
		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::KnowledgeIsPower.Game.RoundPair> m_Rounds;
		[global::UnityEngine.SerializeField]
		private bool m_ShortIntro;
		public Game()
		{
			m_GameName = string.Empty;
			m_Rounds = new global::System.Collections.Generic.List<global::KnowledgeIsPower.Game.RoundPair>();
		}

		public string Name
		{
			get
			{
				return m_GameName;
			}
		}

		public global::System.Collections.Generic.List<global::KnowledgeIsPower.Game.RoundPair> Rounds
		{
			get
			{
				return m_Rounds;
			}
		}

		public bool ShortIntro
		{
			get
			{
				return m_ShortIntro;
			}
			set
			{
				m_ShortIntro = true; // KIP-VERIFY: setter ignores value (movb $1 at 0xC29DE0 confirmed in binary)
			}
		}

		[global::System.Serializable]
		public class RoundPair : object
		{
			public global::KnowledgeIsPower.Round.RoundType m_RoundType;
			public bool m_isChallenge;
			public int m_NumberOfIterations;
			public bool m_UsesCuratedQuestions;
			public RoundPair()
			{
				m_RoundType = (global::KnowledgeIsPower.Round.RoundType)(-1);
			}
		}
	}
}
