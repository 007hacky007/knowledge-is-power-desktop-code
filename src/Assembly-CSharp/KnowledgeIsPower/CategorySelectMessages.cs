namespace KnowledgeIsPower
{
	[global::System.Serializable]
	public static class CategorySelectMessages : object
	{
		private static global::Wish.Core.TypeFactory s_Factory;
		private static bool s_Initialised;
		static CategorySelectMessages()
		{
			s_Factory = new global::Wish.Core.TypeFactory();
			s_Initialised = false;
		}

		public static global::KnowledgeIsPower.ServerCategorySelectChoices.CategorySelectPair GetCategorySelectMember()
		{
			Initialise();
			return s_Factory.GetMember<global::KnowledgeIsPower.ServerCategorySelectChoices.CategorySelectPair>();
		}

		public static void ReturnMember<T>(T item) where T : global::Wish.Core.IPoolItem
		{
			s_Factory.ReturnMember(item);
		}

		private static void Initialise()
		{
			if (!s_Initialised)
			{
				s_Factory.AddPool<global::KnowledgeIsPower.ServerCategorySelectChoices.CategorySelectPair>(4);
				s_Initialised = true;
			}
		}
	}
}
