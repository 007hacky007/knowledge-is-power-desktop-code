// PS4 native layer replaced by a managed no-op stand-in (desktop port).
namespace Wish.Core
{
	public class PS4ErrorDialog : object
	{
		private static readonly PortCommonDialogState s_state = new PortCommonDialogState("PS4ErrorDialog");
		public PS4ErrorDialog() { }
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
		public static uint GetStatus()
		{
			return (uint)s_state.Status;
		}
		public static int Open(int errorCode)
		{
			return s_state.Open("error 0x" + errorCode.ToString("X8"));
		}
		public static uint UpdateStatus()
		{
			return (uint)s_state.Update();
		}
		public enum SceErrorDialogStatus : int
		{
			SCE_ERROR_DIALOG_STATUS_NONE = 0,
			SCE_ERROR_DIALOG_STATUS_INITIALIZED = 1,
			SCE_ERROR_DIALOG_STATUS_RUNNING = 2,
			SCE_ERROR_DIALOG_STATUS_FINISHED = 3,
		}
	}
}
