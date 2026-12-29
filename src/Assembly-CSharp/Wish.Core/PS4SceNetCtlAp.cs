// PS4 native layer replaced by a managed no-op stand-in (desktop port).
namespace Wish.Core
{
	public class PS4SceNetCtlAp : object
	{
		public PS4SceNetCtlAp() { }
		public static int Initialize() { return default; }
		public static int StartWifi() { return default; }
		public static bool Tick() { return default; }
		public static string GetPS4IPAddress() { return default; }
		public static string GetWifiPassword() { return default; }
		public static string GetSSID() { return default; }
		public static int CheckCallback() { return default; }
		public static int Stop() { return default; }
		public static bool GetIsActive() { return default; }
	}
}
