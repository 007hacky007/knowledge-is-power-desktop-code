// PS4 native layer replaced by a managed no-op stand-in (desktop port).
namespace Wish.Core
{
	public class PS4InvitationDialog : object
	{
		private static readonly PortCommonDialogState s_state = new PortCommonDialogState("PS4InvitationDialog");
		public PS4InvitationDialog() { }
		public static int LoadModule()
		{
			return 0;
		}
		public static int UnloadModule()
		{
			return 0;
		}
		public static int InitialiseInvitationDialog()
		{
			return s_state.Initialize();
		}
		public static int TerminateInvitationDialog()
		{
			return s_state.Terminate();
		}
		public static int OpenInvitationDialogSend(string userMessage, string sessionIDData, global::System.IntPtr id_list, int cnt)
		{
			return s_state.Open("invitation send: " + userMessage);
		}
		public static int OpenInvitationDialogReceive()
		{
			return s_state.Open("invitation receive");
		}
		public static int UpdateInvitationDialogStatus()
		{
			return s_state.Update();
		}
		public static int CloseInvitationDialog()
		{
			return s_state.Close();
		}
	}
}
