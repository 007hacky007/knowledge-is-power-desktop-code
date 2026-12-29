// Instance wrapper over the managed PS4 stand-in (desktop port).
namespace Wish.Core
{
	public class PS4SceNetCtlApImpl : object, global::Wish.Core.IPS4SceNetCtlApImpl
	{
		public PS4SceNetCtlApImpl() { }
		public int Initialize() { return PS4SceNetCtlAp.Initialize(); }
		public int StartWifi() { return PS4SceNetCtlAp.StartWifi(); }
		public bool Tick() { return PS4SceNetCtlAp.Tick(); }
		public string GetPS4IPAddress() { return PS4SceNetCtlAp.GetPS4IPAddress(); }
		public string GetWifiPassword() { return PS4SceNetCtlAp.GetWifiPassword(); }
		public string GetSSID() { return PS4SceNetCtlAp.GetSSID(); }
		public int CheckCallback() { return PS4SceNetCtlAp.CheckCallback(); }
		public int Stop() { return PS4SceNetCtlAp.Stop(); }
		public bool GetIsActive() { return PS4SceNetCtlAp.GetIsActive(); }
	}
}
