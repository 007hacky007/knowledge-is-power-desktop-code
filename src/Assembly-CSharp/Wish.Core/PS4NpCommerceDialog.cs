// PS4 native layer replaced by a managed no-op stand-in (desktop port).
namespace Wish.Core
{
	public class PS4NpCommerceDialog : object
	{
		private static readonly PortCommonDialogState s_state = new PortCommonDialogState("PS4NpCommerceDialog");
		public PS4NpCommerceDialog() { }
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
		public static int GetResult(ref int result, ref bool authorized)
		{
			authorized = false; if (!s_state.IsFinished) { return PortCommonDialogState.ErrorInvalidState; } result = 1; return 0;
		}
		public static uint GetStatus()
		{
			return (uint)s_state.Status;
		}
		public static int Open_Plus(int features)
		{
			return s_state.Open("PlayStation Plus upsell, features " + features);
		}
		public static uint UpdateStatus()
		{
			return (uint)s_state.Update();
		}
	}
}
