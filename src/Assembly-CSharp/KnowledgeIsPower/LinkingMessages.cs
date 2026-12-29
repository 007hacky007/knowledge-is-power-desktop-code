namespace KnowledgeIsPower
{
	[global::System.Serializable]
	public static class LinkingMessages : object
	{
		private static global::Wish.Core.TypeFactory s_Factory;
		private static bool s_Initialised;
		static LinkingMessages()
		{
			s_Factory = new global::Wish.Core.TypeFactory();
			s_Initialised = false;
		}

		public static global::KnowledgeIsPower.ServerBeginLinkingAnsweringPhase.LinkingAnswer GetLinkingMember()
		{
			Initialise();
			return s_Factory.GetMember<global::KnowledgeIsPower.ServerBeginLinkingAnsweringPhase.LinkingAnswer>();
		}

		public static void ReturnMember<T>(T item) where T : global::Wish.Core.IPoolItem
		{
			s_Factory.ReturnMember(item);
		}

		private static void Initialise()
		{
			if (!s_Initialised)
			{
				s_Factory.AddPool<global::KnowledgeIsPower.ServerBeginLinkingAnsweringPhase.LinkingAnswer>(30);
				s_Initialised = true;
			}
		}
	}
}
