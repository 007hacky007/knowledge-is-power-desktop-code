// PS4 native layer replaced by a managed no-op stand-in (desktop port).
public class PS4OnlineDataComms : object, global::Wish.Core.IDataCommsProvider
{
	private const int s_numReceiveBuffers = 64;
	private global::System.Collections.Generic.List<global::PS4OnlineDataComms.ReceiveBuffer> m_receivedDatas;
	private global::System.Collections.Generic.List<global::PS4OnlineDataComms.ReceiveBuffer> m_receivedSegments;
	private static global::PS4OnlineDataComms m_instance;
	private byte[] m_dataSendBuffer;
	private global::Wish.Core.TypeFactory m_factory;
	public PS4OnlineDataComms() { }
	public bool TryGetData(int dataTransferID, string senderID, byte[] buffer, ref int dataSize) { return default; }
	public void ResetConnection(string receiverUID) { }
	public bool GetSendCompleted(string peerUID) { return default; }
	public bool GetSendActivityFlag(string peerUID) { return default; }
	public void ResetSendActivityFlag(string clientUID) { }
	public bool StartDataSend(int transferID, string peerUID, byte[] data, int dataSize) { return default; }
	public bool GetIsAnyActivity() { return default; }
	public void Initialise() { }
	public void OnClientDisconnected(string peerUID, int slotID, global::Wish.Core.SocketAddress socketAddr) { }
	private void SegmentReceive(byte[] buffer, int len, int offset, int transferID) { }
	private void BufferReceived(byte[] data, int dataLen, int commsIdx) { }
	public void Update() { }
	public void OnLeaveOnlineGame() { }
	public void OnPeerDisconnected(int commsIdx) { }
	public global::Wish.Core.INetworkHelpers _networkHelpers { private get; set; }
	public static global::PS4OnlineDataComms Instance { get { if (m_instance == null) { m_instance = new global::PS4OnlineDataComms(); } return m_instance; } }
	public event global::Wish.Core.DataComms.OnTransferDelegate OnReceiveActivity;

	private sealed class ReceiveBuffer : object, global::Wish.Core.IPoolItem
	{
		public byte[] DataBuffer;
		public int DataSize;
		public int TransferID;
		public int SenderCommsIdx;
		private int ReadOffset;
		public ReceiveBuffer() { }
		public void Reset() { }
	}
}
