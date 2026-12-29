namespace KnowledgeIsPower
{
	[global::System.Serializable]
	public static class TriviaMessages : object
	{
		private static global::Wish.Core.TypeFactory s_Factory;
		private static bool s_Initialised;
		static TriviaMessages()
		{
			s_Factory = new global::Wish.Core.TypeFactory();
			s_Initialised = false;
		}

		public static global::KnowledgeIsPower.ServerBeginTriviaAnsweringPhase.TriviaAnswer GetTriviaMember()
		{
			Initialise();
			return s_Factory.GetMember<global::KnowledgeIsPower.ServerBeginTriviaAnsweringPhase.TriviaAnswer>();
		}
		public static global::KnowledgeIsPower.ServerBeginTriviaAnsweringPhase.PowerPlayEffect GetPowerPlayMember()
		{
			Initialise();
			return s_Factory.GetMember<global::KnowledgeIsPower.ServerBeginTriviaAnsweringPhase.PowerPlayEffect>();
		}
		public static void ReturnMember<T>(T item) where T : global::Wish.Core.IPoolItem
		{
			s_Factory.ReturnMember(item);
		}
		private static void Initialise()
		{
			if (!s_Initialised)
			{
				s_Factory.AddPool<global::KnowledgeIsPower.ServerBeginTriviaAnsweringPhase.PowerPlayEffect>(3);
				s_Factory.AddPool<global::KnowledgeIsPower.ServerBeginTriviaAnsweringPhase.TriviaAnswer>(4);
				s_Initialised = true;
			}
		}
	}
}
