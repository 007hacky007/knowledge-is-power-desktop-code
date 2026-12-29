// PS4 native layer replaced by a managed no-op stand-in (desktop port).
public class PS4OnlineStats : global::Wish.Core.Singleton<global::PS4OnlineStats>
{
	public static bool s_dumpPeerStatsToTTY;
	public static bool s_guiDisplay;
	private const int s_graphSize = 150;
	private const float s_matching2SignalingStatUpdateFreqSec = 1f;
	private float m_matching2SignalingStatUpdateSec;
	private const float s_gateWaitPollFreqSec = 1f;
	private float m_gateWaitPollSec;
	private global::UnityEngine.GUIStyle m_graphLabelStyle;
	private global::Wish.Core.MovingAverage m_packetLossStat;
	private const int s_ignorePacketLossStatNum = 60;
	private int m_ignorePacketLossStats;
	private const int s_transferSizeThresholdBytes = 10240;
	private global::Wish.Core.MovingAverage m_kbPerSecStat;
	private const float s_transferFakeStatTimeSec = 10f;
	private float m_transferFakeStatTime;
	private bool m_haveReceivedRealTransferData;
	private global::UnityEngine.GUIStyle m_rightAlignStyle;
	private const float s_packetLossBadConnectionPCThresh = 25f;
	private const float s_kbPerSecBadConnectionThresh = 1.5f;
	private const float s_gateWaitBadConnectionThresh = 10f;
	private global::System.Collections.Generic.List<string> _peerUIDs;
	public PS4OnlineStats() { }
	private void Start() { }
	private void Update() { }
	private void OnSyncGatePassed(float waitTime) { }
	private void Awake() { base.Awake(this); }
	private void OnContentSendCompleted(int transferID, string peerUID, float transferDuration, global::ContentSend.ContentType transferType, int sizeBytes) { }
	public bool IsBadConnection { get { return default; } }
}
