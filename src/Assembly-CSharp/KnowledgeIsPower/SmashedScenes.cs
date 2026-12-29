namespace KnowledgeIsPower
{
	public class SmashedScenes : global::UnityEngine.MonoBehaviour
	{
		public global::KnowledgeIsPower.SmashedScenes.SceneRoots[] sceneRoots;
		public global::System.Collections.Generic.Dictionary<global::KnowledgeIsPower.SceneLoad, global::KnowledgeIsPower.WishScene> scenes;
		private static global::KnowledgeIsPower.SmashedScenes m_instance;
		public SmashedScenes() { }
		private void Awake()
		{
			m_instance = this;
			scenes = new global::System.Collections.Generic.Dictionary<global::KnowledgeIsPower.SceneLoad, global::KnowledgeIsPower.WishScene>(10);
			for (int i = 0; i < sceneRoots.Length; i++)
			{
				scenes.Add(sceneRoots[i].SceneLoad, sceneRoots[i].Scene);
			}
		}

		public static global::KnowledgeIsPower.SmashedScenes Instance
		{
			get
			{
				return m_instance;
			}
		}

		[global::System.Serializable]
		public struct SceneRoots
		{
			public global::KnowledgeIsPower.SceneLoad SceneLoad;
			public global::KnowledgeIsPower.WishScene Scene;
		}
	}
}
