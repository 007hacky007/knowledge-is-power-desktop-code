// PS4 native layer replaced by a managed no-op stand-in (desktop port).
namespace Wish.Core
{
	public class PS4Rudp : object
	{
		public const int SCE_RUDP_MUXMODE_P2P = 1;
		public const int SCE_RUDP_POLL_OP_ADD = 1;
		public const int SCE_RUDP_POLL_OP_MODIFY = 2;
		public const int SCE_RUDP_POLL_OP_REMOVE = 3;
		public const int SCE_RUDP_POLL_EV_READ = 1;
		public const int SCE_RUDP_POLL_EV_WRITE = 2;
		public const int SCE_RUDP_POLL_EV_FLUSH = 4;
		public const int SCE_RUDP_POLL_EV_ERROR = 8;
		public const int SCE_RUDP_ERROR_END_OF_DATA = -2139684828;
		public const int SCE_RUDP_ERROR_WOULDBLOCK = -2139684842;
		public const int SCE_RUDP_ERROR_INVALID_CONTEXT_ID = -2139684861;
		public static readonly int s_pollWaitEventsSizeBytes;
		public PS4Rudp() { }
		public static int LoadModule() { return default; }
		public static int UnloadModule() { return default; }
		public static int EnableInternalIOThread(uint stackSize, uint priority) { return default; }
		public static int End() { return default; }
		public static int SetEventHandler() { return default; }
		public static int GetMaxSegmentSize() { return default; }
		public static int Init(byte[] memPool, int memPoolSize) { return default; }
		public static int SetMaxSegmentSize(uint mss) { return default; }
		public static int CreateContext() { return default; }
		public static int GetOption(int ctxId, int option, byte[] optVal, int optLen) { return default; }
		public static int SetOption(int ctxId, int option, byte[] optVal, int optLen) { return default; }
		public static int GetContextStatus_state(int ctxId) { return default; }
		public static int GetContextStatus(int ctxId, global::System.IntPtr status, int statusSize) { return default; }
		public static int GetStatus(global::System.IntPtr status, int statusSize) { return default; }
		public static int Bind(int ctxId, int soc, uint vport, uint muxMode) { return default; }
		public static int Initiate(int family, string ip, uint port, int ctxId, uint vport) { return default; }
		public static int Terminate(int ctxId) { return default; }
		public static int Flush(int ctxId) { return default; }
		public static int NetFlush() { return default; }
		public static int GetNumberOfPacketsToRead(int ctxId) { return default; }
		public static int GetSizeReadable(int ctxId) { return default; }
		public static int GetSizeWritable(int ctxId) { return default; }
		public static int Read(int ctxId, byte[] data, int len, uint flags) { return default; }
		public static int Write(int ctxId, byte[] data, int len, uint flags) { return default; }
		public static int PollCancel(int pollId) { return default; }
		public static int PollControl(int pollId, int op, int ctxId, uint events) { return default; }
		public static int PollCreate(int size) { return default; }
		public static int PollDestroy(int pollId) { return default; }
		public static int PollWait(int pollId, global::System.IntPtr events, int eventSizeBytes, int timeout) { return default; }
		public static int GetContextStatus(int ctxId, ref global::Wish.Core.PS4Rudp.SceRudpContextStatus contextStatus) { return default; }
		public static int GetStatus(ref global::Wish.Core.PS4Rudp.SceRudpStatus status) { return default; }

		public enum ContextState : int
		{
			SCE_RUDP_STATE_IDLE = 0,
			SCE_RUDP_STATE_CLOSED = 1,
			SCE_RUDP_STATE_SYN_SENT = 2,
			SCE_RUDP_STATE_SYN_RCVD = 3,
			SCE_RUDP_STATE_ESTABLISHED = 4,
			SCE_RUDP_STATE_CLOSE_WAIT = 5,
		}

		public enum Option : int
		{
			SCE_RUDP_OPTION_MAX_PAYLOAD = 1,
			SCE_RUDP_OPTION_SNDBUF = 2,
			SCE_RUDP_OPTION_RCVBUF = 3,
			SCE_RUDP_OPTION_NODELAY = 4,
			SCE_RUDP_OPTION_DELIVERY_CRITICAL = 5,
			SCE_RUDP_OPTION_ORDER_CRITICAL = 6,
			SCE_RUDP_OPTION_NONBLOCK = 7,
			SCE_RUDP_OPTION_STREAM = 8,
			SCE_RUDP_OPTION_CONNECTION_TIMEOUT = 9,
			SCE_RUDP_OPTION_CLOSE_WAIT_TIMEOUT = 10,
			SCE_RUDP_OPTION_AGGREGATION_TIMEOUT = 11,
			SCE_RUDP_OPTION_LAST_ERROR = 14,
			SCE_RUDP_OPTION_READ_TIMEOUT = 15,
			SCE_RUDP_OPTION_WRITE_TIMEOUT = 16,
			SCE_RUDP_OPTION_FLUSH_TIMEOUT = 17,
			SCE_RUDP_OPTION_KEEP_ALIVE_INTERVAL = 18,
			SCE_RUDP_OPTION_KEEP_ALIVE_TIMEOUT = 19,
		}

		public struct SceRudpContextStatus
		{
			public uint state;
			public int parentId;
			public uint children;
			public uint lostPackets;
			public uint sentPackets;
			public uint rcvdPackets;
			public ulong sentBytes;
			public ulong rcvdBytes;
			public uint retransmission;
			public uint rtt;
		}

		public struct SceRudpStatus
		{
			public ulong sentUdpBytes;
			public ulong rcvdUdpBytes;
			public uint sentUdpPackets;
			public uint rcvdUdpPackets;
			public ulong sentUserBytes;
			public uint sentUserPackets;
			public uint sentLatencyCriticalPackets;
			public ulong rcvdUserBytes;
			public uint rcvdUserPackets;
			public uint rcvdLatencyCriticalPackets;
			public uint sentSynPackets;
			public uint rcvdSynPackets;
			public uint sentUsrPackets;
			public uint rcvdUsrPackets;
			public uint sentPrbPackets;
			public uint rcvdPrbPackets;
			public uint sentRstPackets;
			public uint rcvdRstPackets;
			public uint lostPackets;
			public uint retransmittedPackets;
			public uint reorderedPackets;
			public uint currentContexts;
			public ulong sentQualityLevel1Bytes;
			public ulong rcvdQualityLevel1Bytes;
			public uint sentQualityLevel1Packets;
			public uint rcvdQualityLevel1Packets;
			public ulong sentQualityLevel2Bytes;
			public ulong rcvdQualityLevel2Bytes;
			public uint sentQualityLevel2Packets;
			public uint rcvdQualityLevel2Packets;
			public ulong sentQualityLevel3Bytes;
			public ulong rcvdQualityLevel3Bytes;
			public uint sentQualityLevel3Packets;
			public uint rcvdQualityLevel3Packets;
			public ulong sentQualityLevel4Bytes;
			public ulong rcvdQualityLevel4Bytes;
			public uint sentQualityLevel4Packets;
			public uint rcvdQualityLevel4Packets;
			public uint allocs;
			public uint frees;
			public uint memCurrent;
			public uint memPeak;
			public uint establishedConnections;
			public uint failedConnections;
			public uint failedConnectionsReset;
			public uint failedConnectionsRefused;
			public uint failedConnectionsTimeout;
			public uint failedConnectionsVersionMismatch;
			public uint failedConnectionsTransportTypeMismatch;
			public uint failedConnectionsQualityLevelMismatch;
		}

		public struct SceRudpPollEvent
		{
			public int ctxId;
			public ushort reqEvents;
			public ushort rtnEvents;
		}

		public struct PollWaitEvents
		{
			public global::Wish.Core.PS4Rudp.SceRudpPollEvent event0;
			public global::Wish.Core.PS4Rudp.SceRudpPollEvent event1;
			public global::Wish.Core.PS4Rudp.SceRudpPollEvent event2;
			public global::Wish.Core.PS4Rudp.SceRudpPollEvent event3;
		}
	}
}
