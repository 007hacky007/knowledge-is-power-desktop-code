// PS4 native layer replaced by a managed no-op stand-in (desktop port).
namespace Wish.Core
{
	public class PS4NpWordFilter : object
	{
		private static int s_nextId;
		public const int SCE_NP_WORD_FILTER_CENSOR_COMMENT_MAXLEN = 1024;
		public const int SCE_NP_WORD_FILTER_SANITIZE_COMMENT_MAXLEN = 1024;
		public PS4NpWordFilter() { }
		public static int LoadModule() { return default; }
		public static int UnloadModule() { return default; }
		public static int CreateTitleCtx()
		{
			return global::System.Threading.Interlocked.Increment(ref s_nextId);
		}
		public static int CreateRequest(int titleCtxId)
		{
			return global::System.Threading.Interlocked.Increment(ref s_nextId);
		}
		public static int SanitizeComment(int reqId, byte[] comment, byte[] sanitizedComment, global::System.IntPtr option)
		{
			if (comment == null || sanitizedComment == null) { return unchecked((int)0x80550003); } int n = 0; int lim = global::System.Math.Min(comment.Length, sanitizedComment.Length); while (n < lim && comment[n] != 0) { sanitizedComment[n] = comment[n]; n++; } for (int i = n; i < sanitizedComment.Length; i++) { sanitizedComment[i] = 0; } return 0;
		}
		public static int DeleteRequest(int reqId) { return default; }
	}
}
