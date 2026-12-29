namespace KnowledgeIsPower
{
	public class MultiTextSortingQuestionSet : global::KnowledgeIsPower.QuestionSet
	{
		public MultiTextSortingQuestionSet(global::KnowledgeIsPower.Round.RoundType roundType) : base(roundType) { }
		~MultiTextSortingQuestionSet() { }
		public void AddQuestion(global::KnowledgeIsPower.MultiTextSortingQuestionSet.MultiTextSortingQuestion question)
		{
			base.AddQuestion(question);
		}

		public class MultiTextSortingAnswers : object
		{
			public string m_ContentDescription;
			public global::System.Collections.Generic.List<string> m_Content;
			public MultiTextSortingAnswers()
			{
				m_ContentDescription = string.Empty;
				m_Content = new global::System.Collections.Generic.List<string>();
			}
		}

		public class MultiTextSortingQuestion : global::KnowledgeIsPower.QuestionSet.Question
		{
			public global::System.Collections.Generic.List<global::KnowledgeIsPower.MultiTextSortingQuestionSet.MultiTextSortingAnswers> m_TextAnswers;
			public MultiTextSortingQuestion()
			{
				m_TextAnswers = new global::System.Collections.Generic.List<global::KnowledgeIsPower.MultiTextSortingQuestionSet.MultiTextSortingAnswers>();
			}
		}
	}
}
