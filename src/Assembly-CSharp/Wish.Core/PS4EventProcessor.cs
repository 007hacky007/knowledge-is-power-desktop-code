// PS4 native layer replaced by a managed no-op stand-in (desktop port).
namespace Wish.Core
{
	public class PS4EventProcessor : global::UnityEngine.MonoBehaviour
	{
		public static byte[] m_ManagedMemoryPool;
		public static global::Wish.Core.PS4EventProcessor.SceSystemServiceEventType m_PS4SystemEventType;
		public PS4EventProcessor() { }
		public static int PopEventFromStack(byte[] data) { return default; }
		public static int NumberOfEvents(ref int numOfEvents) { return default; }
		public static int GetSizeOfType() { return default; }
		public static int PopEventFromStack() { return default; }
		private void Start() { }

		public enum SceSystemServiceEventType : int
		{
			SCE_SYSTEM_SERVICE_EVENT_INVALID = -1,
			SCE_SYSTEM_SERVICE_EVENT_ON_RESUME = 268435456,
			SCE_SYSTEM_SERVICE_EVENT_GAME_LIVE_STREAMING_STATUS_UPDATE = 268435457,
			SCE_SYSTEM_SERVICE_EVENT_SESSION_INVITATION = 268435458,
			SCE_SYSTEM_SERVICE_EVENT_ENTITLEMENT_UPDATE = 268435459,
			SCE_SYSTEM_SERVICE_EVENT_GAME_CUSTOM_DATA = 268435460,
			SCE_SYSTEM_SERVICE_EVENT_DISPLAY_SAFE_AREA_UPDATE = 268435461,
			SCE_SYSTEM_SERVICE_EVENT_URL_OPEN = 268435462,
			SCE_SYSTEM_SERVICE_EVENT_LAUNCH_APP = 268435463,
			SCE_SYSTEM_SERVICE_EVENT_APP_LAUNCH_LINK = 268435464,
			SCE_SYSTEM_SERVICE_EVENT_ADDCONTENT_INSTALL = 268435465,
			SCE_SYSTEM_SERVICE_EVENT_OPEN_SHARE_MENU = 805306368,
		}
	}
}
