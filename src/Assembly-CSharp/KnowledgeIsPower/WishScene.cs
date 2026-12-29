namespace KnowledgeIsPower
{
	public class WishScene : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		protected bool m_useLightData;
		[global::UnityEngine.SerializeField]
		protected global::LightProbeSerializable lightProbeData;
		public global::UnityEngine.LightProbeGroup lightProbeGroup;
		public WishScene()
		{
			m_useLightData = true;
		}
		public virtual void Awake()
		{
		}
		public void ResetGI()
		{
			global::UnityEngine.DynamicGI.UpdateEnvironment();
		}
		public virtual void OnLoaded()
		{
		}
		public virtual void SetSceneActive()
		{
			global::UnityEngine.SceneManagement.SceneManager.SetActiveScene(Scene);
		}
		public virtual void SetActive(bool activate)
		{
			gameObject.SetActive(activate);
			if (activate)
			{
				SetLightData();
			}
		}
		public virtual void SetLightData()
		{
			if (lightProbeData != null && lightProbeGroup != null && lightProbeData.lightProbeSets.Length > 0)
			{
				lightProbeGroup.enabled = true;
				global::UnityEngine.Rendering.SphericalHarmonicsL2[] bakedProbes = global::LightProbeSerializable.GenerateHarmonics(lightProbeData, 0);
				global::UnityEngine.LightmapSettings.lightProbes.bakedProbes = bakedProbes;
				lightProbeGroup.enabled = false;
			}
		}
		public global::UnityEngine.SceneManagement.Scene Scene { get; set; }
		public global::LightProbeSerializable LightProbeData
		{
			get
			{
				return lightProbeData;
			}
			set
			{
				lightProbeData = value;
			}
		}
	}
}
