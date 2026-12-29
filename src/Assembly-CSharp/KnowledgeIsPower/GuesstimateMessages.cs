namespace KnowledgeIsPower
{
	[global::System.Serializable]
	public static class GuesstimateMessages : object
	{
		private static global::Wish.Core.TypeFactory s_Factory;
		private static bool s_Initialised;
		static GuesstimateMessages()
		{
			s_Factory = new global::Wish.Core.TypeFactory();
			s_Initialised = false;
		}

		public static global::KnowledgeIsPower.ServerBeginGuesstimateAnsweringPhase.ResourceMapping GetResourceMapping()
		{
			Initialise();
			return s_Factory.GetMember<global::KnowledgeIsPower.ServerBeginGuesstimateAnsweringPhase.ResourceMapping>();
		}

		public static void ReturnMember<T>(T item) where T : global::Wish.Core.IPoolItem
		{
			s_Factory.ReturnMember(item);
		}

		private static void Initialise()
		{
			if (!s_Initialised)
			{
				s_Factory.AddPool<global::KnowledgeIsPower.ServerBeginGuesstimateAnsweringPhase.ResourceMapping>(global::KnowledgeIsPower.GuesstimateQuestionSet.GuesstimateQuestion.s_MaxResources);
				s_Initialised = true;
			}
		}
	}
}
