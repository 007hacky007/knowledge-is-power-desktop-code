namespace KnowledgeIsPower
{
	public class ScenarioColouriser : global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.ScenarioColouriser>
	{
		[global::UnityEngine.SerializeField]
		private global::KnowledgeIsPower.ScenarioColours m_ScenarioColours;
		private string m_BackgroundTintParameterName = "_BackgroundTint";
		private string m_PrimaryTintParameterName = "_PrimaryTint";
		private string m_SecondaryTintParameterName = "_SecondaryTint";
		private global::UnityEngine.Color m_CachedBackgroundTint = global::UnityEngine.Color.white;
		private global::UnityEngine.Color m_CachedPrimaryTint = global::UnityEngine.Color.white;
		private global::UnityEngine.Color m_CachedSecondaryTint = global::UnityEngine.Color.white;
		public ScenarioColouriser() { }
		private void Awake()
		{
			base.Awake(this);
			m_CachedBackgroundTint = m_ScenarioColours.DefaultColours.m_BackgroundTint;
			m_CachedPrimaryTint = m_ScenarioColours.DefaultColours.m_PrimaryTint;
			m_CachedSecondaryTint = m_ScenarioColours.DefaultColours.m_SecondaryTint;
			global::UnityEngine.Shader.SetGlobalColor(m_BackgroundTintParameterName, m_CachedBackgroundTint.linear);
			global::UnityEngine.Shader.SetGlobalColor(m_PrimaryTintParameterName, m_CachedPrimaryTint.linear);
			global::UnityEngine.Shader.SetGlobalColor(m_SecondaryTintParameterName, m_CachedSecondaryTint.linear);
		}
		private void UpdateGlobalColours()
		{
			global::UnityEngine.Shader.SetGlobalColor(m_BackgroundTintParameterName, m_CachedBackgroundTint.linear);
			global::UnityEngine.Shader.SetGlobalColor(m_PrimaryTintParameterName, m_CachedPrimaryTint.linear);
			global::UnityEngine.Shader.SetGlobalColor(m_SecondaryTintParameterName, m_CachedSecondaryTint.linear);
		}
		private bool SetBackgroundColourForCategoryName(string categoryName)
		{
			global::KnowledgeIsPower.ScenarioColours.CategoryColourDetails details = GetBackgroundColourForCategoryName(categoryName);
			if (details == null)
			{
				return false;
			}
			m_CachedBackgroundTint = details.m_BackgroundTint;
			m_CachedPrimaryTint = details.m_PrimaryTint;
			m_CachedSecondaryTint = details.m_SecondaryTint;
			UpdateGlobalColours();
			return true;
		}
		private global::KnowledgeIsPower.ScenarioColours.CategoryColourDetails GetBackgroundColourForCategoryName(string categoryName)
		{
			for (int i = 0; i < m_ScenarioColours.GetNumCategories(); i++)
			{
				global::KnowledgeIsPower.ScenarioColours.CategoryColourDetails details = m_ScenarioColours.GetCategoryDetails(i);
				for (int j = 0; j < details.m_Categories.Count; j++)
				{
					if (details.m_Categories[j] == categoryName)
					{
						return details;
					}
				}
			}
			return null;
		}
		// KIP-DEBUG: -portTheme i0,i1,... forces the room colour of the n-th trivia question to ScenarioColours index i_n (0 Music pink, 1 Performance teal,
		// 2 Belief yellow, 3 Awareness cyan, 4 Movies blue, 5 Experience magenta, 6 Imagination orange, 7 Entertainment green; -1 = leave the category's own).
		// Set consumes an entry, Get (the phone colour message of the same question, sent first) peeks at it.
		private static int s_forcedNext;
		private global::KnowledgeIsPower.ScenarioColours.CategoryColourDetails Forced(bool consume)
		{
			int idx = global::KipPort.PortSeed.ThemeFor(s_forcedNext);
			if (idx < 0) { if (consume) s_forcedNext++; return null; }
			if (consume) s_forcedNext++;
			return m_ScenarioColours.GetCategoryDetails(idx);
		}
		public bool SetBackgroundColourForCategoryNode(global::KnowledgeIsPower.MultiTextTriviaQuestionSet.CategoryNode categoryNode)
		{
			global::KnowledgeIsPower.ScenarioColours.CategoryColourDetails forced = Forced(true);
			if (forced != null)
			{
				m_CachedBackgroundTint = forced.m_BackgroundTint;
				m_CachedPrimaryTint = forced.m_PrimaryTint;
				m_CachedSecondaryTint = forced.m_SecondaryTint;
				UpdateGlobalColours();
				return true;
			}
			while (categoryNode != null)
			{
				if (SetBackgroundColourForCategoryName(categoryNode.m_NodeName))
				{
					return true;
				}
				categoryNode = categoryNode.m_Parent;
			}
			return false;
		}
		public global::KnowledgeIsPower.ScenarioColours.CategoryColourDetails GetBackgroundColourForCategoryNode(global::KnowledgeIsPower.MultiTextTriviaQuestionSet.CategoryNode categoryNode)
		{
			global::KnowledgeIsPower.ScenarioColours.CategoryColourDetails forced = Forced(false);
			if (forced != null)
			{
				return forced;
			}
			while (categoryNode != null)
			{
				global::KnowledgeIsPower.ScenarioColours.CategoryColourDetails details = GetBackgroundColourForCategoryName(categoryNode.m_NodeName);
				if (details != null)
				{
					return details;
				}
				categoryNode = categoryNode.m_Parent;
			}
			return null;
		}
		public void ResetToDefaultColours()
		{
			m_CachedBackgroundTint = m_ScenarioColours.DefaultColours.m_BackgroundTint;
			m_CachedPrimaryTint = m_ScenarioColours.DefaultColours.m_PrimaryTint;
			m_CachedSecondaryTint = m_ScenarioColours.DefaultColours.m_SecondaryTint;
			UpdateGlobalColours();
		}
		public void SetLightProbes()
		{
			global::UnityEngine.GameObject root = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.SceneManager>.Instance.GetCurrentSceneRoot(); // KIP-VERIFY: inlined m_currentScene dict lookup + gameObject; GetCurrentSceneRoot assumed
			global::KnowledgeIsPower.RoomScene roomScene = root.GetComponentInChildren<global::KnowledgeIsPower.RoomScene>();
			if (roomScene != null)
			{
				roomScene.SetLightData(m_CachedPrimaryTint);
			}
		}
		public global::UnityEngine.Color BackgroundTint { get { return m_CachedBackgroundTint; } }
		public global::UnityEngine.Color PrimaryTint { get { return m_CachedPrimaryTint; } }
		public global::UnityEngine.Color SecondaryTint { get { return m_CachedSecondaryTint; } }
	}
}
