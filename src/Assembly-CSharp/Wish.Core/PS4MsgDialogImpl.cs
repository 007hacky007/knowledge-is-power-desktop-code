// Instance wrapper over the managed PS4 stand-in (desktop port).
namespace Wish.Core
{
	public class PS4MsgDialogImpl : object, global::Wish.Core.IPS4MsgDialogImpl
	{
		public PS4MsgDialogImpl() { }
		public int LoadModule() { return PS4MsgDialog.LoadModule(); }
		public int UnloadModule() { return PS4MsgDialog.UnloadModule(); }
		public int Initialize() { return PS4MsgDialog.Initialize(); }
		public int Terminate() { return PS4MsgDialog.Terminate(); }
		public int Close() { return PS4MsgDialog.Close(); }
		public int GetResult(global::System.IntPtr result) { return PS4MsgDialog.GetResult(result); }
		public int GetStatus() { return PS4MsgDialog.GetStatus(); }
		public int Open_User_Msg(string msg, int buttonType) { return PS4MsgDialog.Open_User_Msg(msg, buttonType); }
		public int Open_Progress_Bar(int barType, string msg) { return PS4MsgDialog.Open_Progress_Bar(barType, msg); }
		public int Open_System_Msg(int sysMsgType) { return PS4MsgDialog.Open_System_Msg(sysMsgType); }
		public int UpdateStatus() { return PS4MsgDialog.UpdateStatus(); }
		public int ProgressBarInc(int target, uint delta) { return PS4MsgDialog.ProgressBarInc(target, delta); }
		public int ProgressBarSetMsg(int target, string barMsg) { return PS4MsgDialog.ProgressBarSetMsg(target, barMsg); }
		public int ProgressBarSetValue(int target, uint rate) { return PS4MsgDialog.ProgressBarSetValue(target, rate); }
		public int GetResult(ref global::Wish.Core.PS4MsgDialog.SceMsgDialogResult result) { return PS4MsgDialog.GetResult(ref result); }
	}
}
