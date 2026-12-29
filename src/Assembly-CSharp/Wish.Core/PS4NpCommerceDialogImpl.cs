// Instance wrapper over the managed PS4 stand-in (desktop port).
namespace Wish.Core
{
	public class PS4NpCommerceDialogImpl : object, global::Wish.Core.IPS4NpCommerceDialogImpl
	{
		public PS4NpCommerceDialogImpl() { }
		public int LoadModule() { return PS4NpCommerceDialog.LoadModule(); }
		public int UnloadModule() { return PS4NpCommerceDialog.UnloadModule(); }
		public int Initialize() { return PS4NpCommerceDialog.Initialize(); }
		public int Terminate() { return PS4NpCommerceDialog.Terminate(); }
		public int Close() { return PS4NpCommerceDialog.Close(); }
		public int GetResult(ref int result, ref bool authorized) { return PS4NpCommerceDialog.GetResult(ref result, ref authorized); }
		public uint GetStatus() { return PS4NpCommerceDialog.GetStatus(); }
		public int Open_Plus(int features) { return PS4NpCommerceDialog.Open_Plus(features); }
		public uint UpdateStatus() { return PS4NpCommerceDialog.UpdateStatus(); }
	}
}
