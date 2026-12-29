// PS4 native layer replaced by a managed no-op stand-in (desktop port).
public class PS4Wifi : global::Wish.Core.Singleton<global::PS4Wifi>
{
	private string m_ipAddress;
	private string m_wifiPassword;
	private string m_ssid;
	private bool m_isActive;
	private bool m_startRequested;
	private bool m_changingActivation;
	private global::System.Collections.IEnumerator m_coroutine;
	public float m_streamingGuardAreaFrontEndX1;
	public float m_streamingGuardAreaFrontEndY1;
	public float m_streamingGuardAreaFrontEndX2;
	public float m_streamingGuardAreaFrontEndY2;
	public float m_streamingGuardAreaMenuX1;
	public float m_streamingGuardAreaMenuY1;
	public float m_streamingGuardAreaMenuX2;
	public float m_streamingGuardAreaMenuY2;
	private global::PS4Wifi.StreamingGuardArea m_currentStreamingGuardArea;
	private global::PS4Wifi.StreamingGuardArea m_targetStreamingGuardArea;
	public PS4Wifi() { }
	public void SetTargetStreamingGuardArea(global::PS4Wifi.StreamingGuardArea guardArea) { }
	public void TrySetActive(bool active) { }
	private void Awake() { base.Awake(this); }
	private void Start() { }
	private global::System.Collections.IEnumerator DoStopPS4Wifi() { yield break; }
	private global::System.Collections.IEnumerator DoStartPS4Wifi() { yield break; }
	public void Update() { }
	private void OnHotspotActivated() { }
	private void TryUpdateStreamingGuardArea() { }
	public string GetPS4WifiPassword() { return default; }
	public string GetPS4WifiSSID() { return default; }
	public global::Wish.Core.INetworkHelpers _networkHelpers { private get; set; }
	public global::Wish.Core.IGameLiveStreaming _gameLiveStreaming { private get; set; }
	public global::Wish.Core.CommonDialog.GetCanStartDelegate _commonDialogGetCanStart { private get; set; }
	public global::Wish.Core.IMsgDialog _msgDialog { private get; set; }
	public global::Wish.Core.IPS4SceNetCtlApImpl _ps4SceNetCtlApImpl { private get; set; }
	public bool Available { get; set; }
	public bool ShowPassword { get; set; }
	public bool Active { get { return default; } }
	public bool Busy { get { return default; } }
	public event global::System.Action OnActiveChanged;

	public enum StreamingGuardArea : int
	{
		None = 0,
		FrontEnd = 1,
		Menu = 2,
	}
}
