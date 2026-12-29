namespace KnowledgeIsPower
{
	public abstract class CreditsView<T> : global::KnowledgeIsPower.CreditsView where T : global::ICreditsLine
	{
		protected CreditsView() { }
		public override void PopulateView(global::ICreditsLine creditsLine)
		{
			PopulateView((T)creditsLine);
		}

		public abstract void PopulateView(T creditsLine);
	}
}
