// Instance wrapper over the managed PS4 stand-in (desktop port).
namespace Wish.Core
{
	public class PS4InvitationDialogImpl : object, global::Wish.Core.IPS4InvitationDialogImpl
	{
		public PS4InvitationDialogImpl() { }
		public int LoadModule() { return PS4InvitationDialog.LoadModule(); }
		public int UnloadModule() { return PS4InvitationDialog.UnloadModule(); }
		public int InitialiseInvitationDialog() { return PS4InvitationDialog.InitialiseInvitationDialog(); }
		public int TerminateInvitationDialog() { return PS4InvitationDialog.TerminateInvitationDialog(); }
		public int OpenInvitationDialogSend(string userMessage, string sessionIDData, global::System.IntPtr id_list, int cnt) { return PS4InvitationDialog.OpenInvitationDialogSend(userMessage, sessionIDData, id_list, cnt); }
		public int OpenInvitationDialogReceive() { return PS4InvitationDialog.OpenInvitationDialogReceive(); }
		public int UpdateInvitationDialogStatus() { return PS4InvitationDialog.UpdateInvitationDialogStatus(); }
		public int CloseInvitationDialog() { return PS4InvitationDialog.CloseInvitationDialog(); }
	}
}
