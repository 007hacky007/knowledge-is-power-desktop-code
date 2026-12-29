// PS4 native layer replaced by a managed no-op stand-in (desktop port).
namespace Wish.Core
{
	public class PS4Net : object
	{
		public const int SCE_NET_AF_INET = 2;
		public const int SCE_NET_SOCK_STREAM = 1;
		public const int SCE_NET_SOCK_DGRAM = 2;
		public const int SCE_NET_SOCK_RAW = 3;
		public const int SCE_NET_SOCK_DGRAM_P2P = 6;
		public const int SCE_NET_SOCK_STREAM_P2P = 10;
		public const int SCE_NP_PORT = 3658;
		public const int SCE_NET_SOL_SOCKET = 65535;
		public const int SCE_NET_SO_POLICY = 4609;
		public const int SCE_NET_ETHER_ADDR_LEN = 6;
		public const int SCE_NET_ETHER_ADDRSTRLEN = 18;
		public PS4Net() { }
		public static int CreateSocket(string name, int family, int type, int protocol) { return default; }
		public static int SocketBind(int sock, int family, string host, uint port, uint vport) { return default; }
		public static int SocketBind_Any(int sock, int family, uint port, uint vport) { return default; }
		public static int SocketClose(int sock) { return default; }
		public static int EmulationSet(global::System.IntPtr param, int flags) { return default; }
		public static int EmulationGet(global::System.IntPtr param, int flags) { return default; }
		public static int Setsockopt(int s, int level, int optname, byte[] optval, int optlen) { return default; }
		public static int GetMacAddress(global::System.IntPtr addr, int flags) { return default; }
		public static int EtherNtostr(global::System.IntPtr n, char[] sb, int len) { return default; }
		public static int EmulationSet(ref global::Wish.Core.PS4Net.SceNetEmulationParam param, int flags) { return default; }
		public static int EmulationGet(ref global::Wish.Core.PS4Net.SceNetEmulationParam param, int flags) { return default; }
		public static int GetMacAddress(ref string macAddressStr) { return default; }

		public struct SceNetEmulationParam
		{
			public ushort option_number;
			public ushort result;
			public uint flags;
			public uint policy;
			public uint oflags;
			public ushort send_drop_rate;
			public ushort send_drop_duration;
			public ushort send_pass_duration;
			public ushort send_delay_time;
			public ushort send_delay_jitter;
			public ushort send_order_rate;
			public ushort send_order_delay_time;
			public ushort send_duplication_rate;
			public uint send_upper_bps_limit;
			public uint send_lower_bps_limit;
			public ushort send_upper_bps_rate;
			public ushort send_lower_bps_rate;
			public ushort send_lower_size_limit;
			public ushort send_upper_size_limit;
			public byte send_reserved1;
			public byte send_reserved2;
			public byte send_reserved3;
			public byte send_reserved4;
			public byte send_reserved5;
			public byte send_reserved6;
			public byte send_reserved7;
			public byte send_reserved8;
			public byte send_reserved9;
			public byte send_reserved10;
			public byte send_reserved11;
			public byte send_reserved12;
			public byte send_reserved13;
			public byte send_reserved14;
			public byte send_reserved15;
			public byte send_reserved16;
			public byte send_reserved17;
			public byte send_reserved18;
			public byte send_reserved19;
			public byte send_reserved20;
			public byte send_reserved21;
			public byte send_reserved22;
			public byte send_reserved23;
			public byte send_reserved24;
			public byte send_reserved25;
			public byte send_reserved26;
			public byte send_reserved27;
			public byte send_reserved28;
			public byte send_reserved29;
			public byte send_reserved30;
			public byte send_reserved31;
			public byte send_reserved32;
			public ushort recv_drop_rate;
			public ushort recv_drop_duration;
			public ushort recv_pass_duration;
			public ushort recv_delay_time;
			public ushort recv_delay_jitter;
			public ushort recv_order_rate;
			public ushort recv_order_delay_time;
			public ushort recv_duplication_rate;
			public uint recv_upper_bps_limit;
			public uint recv_lower_bps_limit;
			public ushort recv_upper_bps_rate;
			public ushort recv_lower_bps_rate;
			public ushort recv_lower_size_limit;
			public ushort recv_upper_size_limit;
			public byte recv_reserved1;
			public byte recv_reserved2;
			public byte recv_reserved3;
			public byte recv_reserved4;
			public byte recv_reserved5;
			public byte recv_reserved6;
			public byte recv_reserved7;
			public byte recv_reserved8;
			public byte recv_reserved9;
			public byte recv_reserved10;
			public byte recv_reserved11;
			public byte recv_reserved12;
			public byte recv_reserved13;
			public byte recv_reserved14;
			public byte recv_reserved15;
			public byte recv_reserved16;
			public byte recv_reserved17;
			public byte recv_reserved18;
			public byte recv_reserved19;
			public byte recv_reserved20;
			public byte recv_reserved21;
			public byte recv_reserved22;
			public byte recv_reserved23;
			public byte recv_reserved24;
			public byte recv_reserved25;
			public byte recv_reserved26;
			public byte recv_reserved27;
			public byte recv_reserved28;
			public byte recv_reserved29;
			public byte recv_reserved30;
			public byte recv_reserved31;
			public byte recv_reserved32;
			public uint pid;
			public byte reserved1;
			public byte reserved2;
			public byte reserved3;
			public byte reserved4;
			public byte reserved5;
			public byte reserved6;
			public byte reserved7;
			public byte reserved8;
			public byte reserved9;
			public byte reserved10;
			public byte reserved11;
			public byte reserved12;
		}

		public struct SceNetEtherAddr
		{
			public byte data_0;
			public byte data_1;
			public byte data_2;
			public byte data_3;
			public byte data_4;
			public byte data_5;
		}
	}
}
