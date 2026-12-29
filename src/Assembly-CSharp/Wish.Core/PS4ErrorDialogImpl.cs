// Instance wrapper over the managed PS4 stand-in (desktop port).
namespace Wish.Core
{
	public class PS4ErrorDialogImpl : object, global::Wish.Core.IPS4ErrorDialogImpl
	{
		public PS4ErrorDialogImpl() { }
		public int LoadModule() { return PS4ErrorDialog.LoadModule(); }
		public int UnloadModule() { return PS4ErrorDialog.UnloadModule(); }
		public int Initialize() { return PS4ErrorDialog.Initialize(); }
		public int Terminate() { return PS4ErrorDialog.Terminate(); }
		public int Close() { return PS4ErrorDialog.Close(); }
		public uint GetStatus() { return PS4ErrorDialog.GetStatus(); }
		public int Open(int errorCode) { return PS4ErrorDialog.Open(errorCode); }
		public uint UpdateStatus() { return PS4ErrorDialog.UpdateStatus(); }
	}
}
