namespace KnowledgeIsPower
{
	public class LinkingQuestionSet : global::KnowledgeIsPower.QuestionSet
	{
		public LinkingQuestionSet(global::KnowledgeIsPower.Round.RoundType roundType) : base(roundType) { }
		~LinkingQuestionSet() { }
		public void AddQuestion(global::KnowledgeIsPower.LinkingQuestionSet.LinkingQuestion question)
		{
			base.AddQuestion(question);
		}

		public class LinkingAnswers : object
		{
			public string m_ContentDescription;
			public global::System.Collections.Generic.List<string> m_Content;
			public LinkingAnswers()
			{
				m_ContentDescription = string.Empty;
				m_Content = new global::System.Collections.Generic.List<string>();
			}
		}

		public class LinkingQuestion : global::KnowledgeIsPower.QuestionSet.Question
		{
			public global::System.Collections.Generic.List<global::KnowledgeIsPower.LinkingQuestionSet.LinkingAnswers> m_TextAnswers;
			public LinkingQuestion()
			{
				m_TextAnswers = new global::System.Collections.Generic.List<global::KnowledgeIsPower.LinkingQuestionSet.LinkingAnswers>();
			}
		}
	}
}
