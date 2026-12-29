namespace KnowledgeIsPower
{
	public class AvatarData : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private string m_AvatarID;
		[global::UnityEngine.SerializeField]
		private string m_PrefabPath;
		[global::UnityEngine.SerializeField]
		private string m_GeoPath;
		[global::UnityEngine.SerializeField]
		private string m_ControllerPath;
		[global::UnityEngine.SerializeField]
		private uint m_AudioState;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Texture2D m_BetTexture;
		public AvatarData()
		{
			m_AvatarID = string.Empty;
			m_PrefabPath = string.Empty;
			m_GeoPath = string.Empty;
			m_ControllerPath = string.Empty;
		}

		public void Setup(string id, string prefabPath, string geoPath, string controllerPath, uint audioState)
		{
			m_AvatarID = id;
			m_PrefabPath = prefabPath;
			m_GeoPath = geoPath;
			m_ControllerPath = controllerPath;
			m_AudioState = audioState;
		}

		public string AvatarID
		{
			get
			{
				return m_AvatarID;
			}
		}

		public string PrefabPath
		{
			get
			{
				return m_PrefabPath;
			}
		}

		public string GeoPath
		{
			get
			{
				return m_GeoPath;
			}
		}

		public string ControllerPath
		{
			get
			{
				return m_ControllerPath;
			}
		}

		public uint AudioState
		{
			get
			{
				return m_AudioState;
			}
		}

		public global::UnityEngine.Texture2D BetTexture
		{
			get
			{
				return m_BetTexture;
			}
		}
	}
}
