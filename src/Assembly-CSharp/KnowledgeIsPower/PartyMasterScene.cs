namespace KnowledgeIsPower
{
	public class PartyMasterScene : global::KnowledgeIsPower.WishScene
	{
		public PartyMasterScene()
		{
			m_useLightData = true;
		}

		public override void OnLoaded()
		{
			global::UnityEngine.Object.DontDestroyOnLoad(this);
		}

		public override void SetActive(bool activate)
		{
		}

		public override void SetLightData()
		{
		}
	}
}
