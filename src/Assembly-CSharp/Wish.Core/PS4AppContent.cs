// PS4 native layer replaced by a managed no-op stand-in (desktop port).
namespace Wish.Core
{
	public class PS4AppContent : object
	{
		public const int SCE_APP_CONTENT_MOUNTPOINT_DATA_MAXSIZE = 16;
		public PS4AppContent() { }
		public static int TemporaryDataFormat(global::System.IntPtr mountPoint) { return default; }
		public static int TemporaryDataGetAvailableSpaceKb(global::System.IntPtr mountPoint, ref uint availableSpaceKb) { return default; }
		public static int TemporaryDataMount2(uint opt, global::System.IntPtr mountPoint) { return default; }
		public static int TemporaryDataUnmount(global::System.IntPtr mountPoint) { return default; }
		public static string GetTemporaryDataMountPath(global::System.IntPtr mountPointPtr) { return default; }

		public struct SceAppContentMountPoint
		{
			public string data;
		}

		public enum SceAppContentTemporaryDataOption : int
		{
			SCE_APP_CONTENT_TEMPORARY_DATA_OPTION_NONE = 0,
			SCE_APP_CONTENT_TEMPORARY_DATA_OPTION_FORMAT = 1,
		}
	}
}
