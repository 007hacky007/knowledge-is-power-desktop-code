namespace KnowledgeIsPower
{
	[global::System.Serializable]
	public abstract class SimpleSingleton<T> : object where T : new()
	{
		private static T s;
		static SimpleSingleton()
		{
			s = default(T);
		}

		protected SimpleSingleton() { }
		public static T Instance
		{
			get
			{
				if (s == null)
				{
					s = new T();
				}
				return s;
			}
		}
	}
}
