// PS4 native layer replaced by a managed no-op stand-in (desktop port).
namespace Wish.Core
{
	public class PS4MsgDialog : object
	{
		private static readonly PortCommonDialogState s_state = new PortCommonDialogState("PS4MsgDialog");
		private static int s_mode;
		public const int SCE_MSG_DIALOG_PROGRESSBAR_TARGET_BAR_DEFAULT = 0;
		public PS4MsgDialog() { }
		public static int LoadModule()
		{
			return 0;
		}
		public static int UnloadModule()
		{
			return 0;
		}
		public static int Initialize()
		{
			return s_state.Initialize();
		}
		public static int Terminate()
		{
			return s_state.Terminate();
		}
		public static int Close()
		{
			return s_state.Close();
		}
		public static int GetResult(global::System.IntPtr result)
		{
			if (!s_state.IsFinished || result == global::System.IntPtr.Zero) { return PortCommonDialogState.ErrorInvalidState; } global::System.Runtime.InteropServices.Marshal.WriteInt32(result, 0, s_mode); global::System.Runtime.InteropServices.Marshal.WriteInt32(result, 4, s_state.ClosedByApp ? 0 : 1); return 0;
		}
		public static int GetStatus()
		{
			return s_state.Status;
		}
		public static int Open_User_Msg(string msg, int buttonType)
		{
			s_mode = 1; return s_state.Open(msg, buttonType == 5 || buttonType == 6);
		}
		public static int Open_Progress_Bar(int barType, string msg)
		{
			s_mode = 2; return s_state.Open(msg, true);
		}
		public static int Open_System_Msg(int sysMsgType)
		{
			s_mode = 3; return s_state.Open(((SceMsgDialogSystemMessageType)sysMsgType).ToString());
		}
		public static int UpdateStatus()
		{
			return s_state.Update();
		}
		public static int ProgressBarInc(int target, uint delta)
		{
			return 0;
		}
		public static int ProgressBarSetMsg(int target, string barMsg)
		{
			return 0;
		}
		public static int ProgressBarSetValue(int target, uint rate)
		{
			return 0;
		}
		public static int GetResult(ref global::Wish.Core.PS4MsgDialog.SceMsgDialogResult result)
		{
			if (!s_state.IsFinished) { return PortCommonDialogState.ErrorInvalidState; } result.mode = s_mode; result.result = s_state.ClosedByApp ? 0 : 1; result.buttonId = 0; return 0;
		}
		public enum SceCommonDialogStatus : int
		{
			SCE_COMMON_DIALOG_STATUS_NONE = 0,
			SCE_COMMON_DIALOG_STATUS_INITIALIZED = 1,
			SCE_COMMON_DIALOG_STATUS_RUNNING = 2,
			SCE_COMMON_DIALOG_STATUS_FINISHED = 3,
		}

		public struct SceMsgDialogResult
		{
			public int mode;
			public int result;
			public int buttonId;
			public string reserved;
		}

		public enum SceMsgDialogSystemMessageType : int
		{
			SCE_MSG_DIALOG_SYSMSG_TYPE_TRC_EMPTY_STORE = 0,
			SCE_MSG_DIALOG_SYSMSG_TYPE_TRC_PSN_CHAT_RESTRICTION = 1,
			SCE_MSG_DIALOG_SYSMSG_TYPE_TRC_PSN_UGC_RESTRICTION = 2,
			SCE_MSG_DIALOG_SYSMSG_TYPE_TRC_WARNING_SWITCH_TO_SIMULVIEW = 3,
		}

		public enum SceCommonDialogResultResult : int
		{
			SCE_COMMON_DIALOG_RESULT_OK = 0,
			SCE_COMMON_DIALOG_RESULT_USER_CANCELED = 1,
			SCE_NP_COMMERCE_DIALOG_RESULT_PURCHASED = 2,
		}
	}
}
