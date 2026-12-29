namespace KnowledgeIsPower
{
	public abstract class RoundFlow : object
	{
		protected RoundFlow()
		{
		}
		public abstract global::System.Collections.IEnumerator Run();
		public virtual void End()
		{
		}
	}
}
