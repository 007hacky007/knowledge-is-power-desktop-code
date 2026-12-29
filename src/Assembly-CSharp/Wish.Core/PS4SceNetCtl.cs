// PS4 native layer replaced by a managed no-op stand-in (desktop port).
namespace Wish.Core
{
	public class PS4SceNetCtl : object
	{
		public PS4SceNetCtl() { }
		public static int GetRSSIPercentage() { return default; }
		public static bool GetNetInfoStats(out global::Wish.Core.PS4SceNetCtl.InfoStats stats) { stats = default; return default; }
		public static void ShowNetStat() { }
		public static void ShowIfConfig() { }
		public static int GetNatInfo(global::System.IntPtr natInfo) { return default; }
		public static int GetDevice(ref uint device) { return default; }
		public static bool NetCtlStates_GetAreAny() { return default; }
		public static bool NetCtlStates_Get(global::System.IntPtr outItem) { return default; }
		public static bool NetCtlStates_GetLostFlag() { return default; }
		public static void NetCtlStates_ClearLostFlag() { }
		public static int GetState(ref int state) { return default; }
		public static int CheckCallback() { return default; }
		public static int RegisterCallback() { return default; }
		public static int UnregisterCallback() { return default; }
		public static int GetResult(int eventType, ref int errorCode) { return default; }

		public struct InfoStats
		{
			public int device;
			public long txBytes;
			public long rxBytes;
		}

		public struct SceNetCtlNatInfo
		{
			public uint size;
			public int stunStatus;
			public int natType;
			public int mappedAddr;
		}

		public enum StunStatus : int
		{
			SCE_NET_CTL_NATINFO_STUN_UNCHECKED = 0,
			SCE_NET_CTL_NATINFO_STUN_FAILED = 1,
			SCE_NET_CTL_NATINFO_STUN_OK = 2,
		}

		public enum NatType : int
		{
			Unknown = 0,
			SCE_NET_CTL_NATINFO_NAT_TYPE_1 = 1,
			SCE_NET_CTL_NATINFO_NAT_TYPE_2 = 2,
			SCE_NET_CTL_NATINFO_NAT_TYPE_3 = 3,
		}

		public struct NetCtlEvent
		{
			public int event_type;
			public int errorCode;
		}

		public enum Device : int
		{
			SCE_NET_CTL_DEVICE_WIRED = 0,
			SCE_NET_CTL_DEVICE_WIRELESS = 1,
		}

		public enum NetCtlState : int
		{
			Unknown = -1,
			SCE_NET_CTL_EVENT_TYPE_DISCONNECTED = 1,
			SCE_NET_CTL_EVENT_TYPE_DISCONNECT_REQ_FINISHED = 2,
			SCE_NET_CTL_EVENT_TYPE_IPOBTAINED = 3,
		}
	}
}
