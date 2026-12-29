// PS4 native layer replaced by a managed no-op stand-in (desktop port).
public class PS4RoomPeerComms : object, global::System.IDisposable
{
	private global::PS4RoomPeerComms.RoomPeer[] m_roomPeers;
	private global::RudpPeer.LogDelegate m_log;
	private global::RudpPeer.LogDelegate m_logError;
	private int m_udpSocketID;
	private bool m_disposed;
	private bool m_rudpInitialized;
	private uint m_appVPort;
	private uint m_rudp_vport;
	private global::System.Threading.Thread m_thread;
	private bool m_threadKill;
	private byte[] m_rudpPool;
	public PS4RoomPeerComms(uint maxDataSize, uint maxPeers, int receiveQueueSizePerPeer, uint rudp_vport, uint appVPort, global::RudpPeer.LogDelegate log, global::RudpPeer.LogDelegate logError) { }
	public void InitRudp(uint rudpPoolSize, uint ioThreadStackSize, uint ioThreadPriority, string localIPAddress) { }
	public int CreateAndBindSocket() { return default; }
	public void CloseSocket() { }
	public void Dispose() { }
	private void DoDispose() { }
	~PS4RoomPeerComms() { }
	public int OnPeerConnected(ushort peerMemberId, string remoteIP, uint remotePort) { return default; }
	public void OnPeerDisconnected(ushort peerMemberId) { }
	public bool TryStartDataSend(int idx, byte[] data, int startIdx, int len) { return default; }
	public void MainUpdate(float deltaTime) { }
	private void ThreadFunc() { }
	public void KillThread() { }
	public void GetActivePeerIDs(global::System.Collections.Generic.List<int> outPeerIDs) { }
	public bool GetPeerIsActive(int idx) { return default; }
	private void OnBufferReceived(byte[] data, int dataLen, int peerIdx) { }
	public bool TryGetRudpContextStatus(int roomPeerCommsIdx, ref global::Wish.Core.PS4Rudp.SceRudpContextStatus contextStatus) { return default; }
	public void OnLeaveOnlineGame() { }
	public void SetSendDelayDelegate(int idx, global::RudpPeer.PickSendDelayDelegate pickSendDelay) { }
	public event global::PS4RoomPeerComms.BufferReceivedDelegate BufferReceived;

	public delegate void BufferReceivedDelegate(byte[] data, int dataLen, int peerIdx);

	public delegate void PeerConnectedDelegate(int peerIdx);

	private sealed class RoomPeer : object
	{
		public ushort peerMemberId;
		public global::RudpPeer rudpPeer;
		public RoomPeer() { }
	}
}
