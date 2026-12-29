// PS4 native layer replaced by a managed no-op stand-in (desktop port).
public class PS4WifiDirectDisplay : global::KnowledgeIsPower.Singleton<global::PS4WifiDirectDisplay>
{
	[global::UnityEngine.SerializeField]
	private global::TMPro.TextMeshProUGUI m_WifiPassword;
	[global::UnityEngine.SerializeField]
	private global::TMPro.TextMeshProUGUI m_WifiSSID;
	[global::UnityEngine.SerializeField]
	private global::UnityEngine.GameObject m_WifiObject;
	private bool m_Active;
	private string m_LocalisedPass;
	private string m_LocalisedSSID;
	public PS4WifiDirectDisplay() { }
	private void Awake() { base.Awake(this); }
	private void Start() { }
	private void OnActiveChanged() { }
	private void SetEnabled(bool enable) { }
	private void Update() { }
	private bool GetAllowShow() { return default; }
	private void UpdatePS4WifiStreamingGuardArea() { }
	private bool IsBusy() { return default; }
	private string GetWiFiSsid() { return default; }
	private string GetWiFiPassword() { return default; }
	public bool Active { get { return default; } set { } }
}
