namespace KnowledgeIsPower
{
	[global::System.Serializable]
	public class Round : object
	{
		[global::UnityEngine.SerializeField]
		private global::KnowledgeIsPower.Round.RoundType m_RoundID;
		[global::UnityEngine.SerializeField]
		private string m_RoundName;
		[global::UnityEngine.SerializeField]
		private string m_RoundNameID;
		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<string> m_QuestionPrefixList;
		[global::UnityEngine.SerializeField]
		private string m_CommentaryPrefix;
		[global::UnityEngine.SerializeField]
		public float m_AnswerDuration;
		public Round()
		{
			m_RoundID = (global::KnowledgeIsPower.Round.RoundType)(-1);
			m_RoundName = string.Empty;
			m_RoundNameID = string.Empty;
			m_QuestionPrefixList = new global::System.Collections.Generic.List<string>();
			m_CommentaryPrefix = string.Empty;
		}

		public global::KnowledgeIsPower.Round.RoundType RoundID
		{
			get
			{
				return m_RoundID;
			}
		}

		public string RoundName
		{
			get
			{
				return m_RoundName;
			}
		}

		public string RoundNameLocalised
		{
			get
			{
				return global::Localisation.GetString(m_RoundNameID);
			}
		}

		public global::System.Collections.Generic.List<string> QuestionPrefixList
		{
			get
			{
				return m_QuestionPrefixList;
			}
		}

		public string CommentaryPrefix
		{
			get
			{
				return m_CommentaryPrefix;
			}
		}

		public float AnswerDuration
		{
			get
			{
				return m_AnswerDuration;
			}
		}

		public enum RoundType : int
		{
			kInvalid = -1,
			kTrivia = 1,
			kGuesstimate = 2,
			kSorting = 3,
			kLinking = 4,
			kFinalRound = 5,
			kDebugTrivia = 101,
		}
	}
}
