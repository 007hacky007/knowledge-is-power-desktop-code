namespace KnowledgeIsPower
{
	public class StartupFlow : global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.StartupFlow>
	{
		public global::UnityEngine.ShaderVariantCollection m_ShaderVariantCollection;
		private bool m_isInitialized;
		public global::UnityEngine.GameObject[] dontDestroy;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject m_deleteOnComplete;
		public StartupFlow() { }
		private void Update()
		{
			if (!m_isInitialized)
			{
				for (int i = 0; i < dontDestroy.Length; i++)
				{
					global::UnityEngine.Object.DontDestroyOnLoad(dontDestroy[i]);
				}
				m_ShaderVariantCollection.WarmUp();
				global::CoroutineManager.FireCoroutine<global::KnowledgeIsPower.SplashScreenFlow>(StartupFlow_Initialisation_Internal(), global::CoroutineManager.GameState.kBoot); // KIP-VERIFY: generic argument SplashScreenFlow taken from the Method_ name in the pseudocode
				m_isInitialized = true;
			}
		}
		private global::System.Collections.IEnumerator StartupFlow_Initialisation_Internal()
		{
			yield return null;
			yield return global::CoroutineManager.FireCoroutine<global::KnowledgeIsPower.SplashScreenFlow>(global::KnowledgeIsPower.SplashScreenFlow.SplashScreen_Internal(), global::CoroutineManager.GameState.kBoot);
			global::UnityEngine.Object.Destroy(m_deleteOnComplete);
			yield return true;
		}
		private void Awake()
		{
			base.Awake(this);
		}
		public void CompleteFlow()
		{
			global::UnityEngine.Object.Destroy(m_deleteOnComplete);
		}
		public global::UnityEngine.GameObject DeleteOnComplete
		{
			get
			{
				return m_deleteOnComplete;
			}
		}
	}
}
