namespace KnowledgeIsPower
{
	public class ScenarioColours : global::UnityEngine.ScriptableObject
	{
		[global::UnityEngine.SerializeField]
		private global::KnowledgeIsPower.ScenarioColours.CategoryColourDetails m_DefaultColours;
		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::KnowledgeIsPower.ScenarioColours.CategoryColourDetails> m_CategoryColourDetails;
		public ScenarioColours()
		{
			m_CategoryColourDetails = new global::System.Collections.Generic.List<global::KnowledgeIsPower.ScenarioColours.CategoryColourDetails>();
		}
		public int GetNumCategories()
		{
			return m_CategoryColourDetails.Count;
		}
		public global::KnowledgeIsPower.ScenarioColours.CategoryColourDetails GetCategoryDetails(int index)
		{
			if (index >= 0 && index < m_CategoryColourDetails.Count)
			{
				return m_CategoryColourDetails[index];
			}
			return null;
		}
		public global::KnowledgeIsPower.ScenarioColours.CategoryColourDetails DefaultColours
		{
			get
			{
				return m_DefaultColours;
			}
		}

		[global::System.Serializable]
		public class CategoryColourDetails : object
		{
			public global::System.Collections.Generic.List<string> m_Categories;
			public global::UnityEngine.Color m_BackgroundTint;
			public global::UnityEngine.Color m_PrimaryTint;
			public global::UnityEngine.Color m_SecondaryTint;
			public CategoryColourDetails()
			{
				m_Categories = new global::System.Collections.Generic.List<string>();
				m_BackgroundTint = default(global::UnityEngine.Color);
				m_PrimaryTint = default(global::UnityEngine.Color);
				m_SecondaryTint = default(global::UnityEngine.Color);
			}
		}
	}
}
