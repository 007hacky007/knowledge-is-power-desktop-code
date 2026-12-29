// PS4 native layer replaced by a managed no-op stand-in (desktop port).
namespace Wish.Core
{
	public class PS4GameLiveStreaming : object
	{
		public PS4GameLiveStreaming() { }
		public static int LoadModule() { return default; }
		public static int UnloadModule() { return default; }
		public static int Initialize() { return default; }
		public static int Terminate() { return default; }
		public static int SetGuardAreas(uint areaCounts, global::System.IntPtr areas) { return default; }
		public static int SetGuardArea(float x1, float y1, float x2, float y2) { return default; }
		public static int ClearGuardArea() { return default; }

		public struct SceGameLiveStreamingGuardArea
		{
			public float x1;
			public float y1;
			public float x2;
			public float y2;
		}
	}
}
