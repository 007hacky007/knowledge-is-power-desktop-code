// PS4 native layer replaced by a managed no-op stand-in (desktop port).
namespace Wish.Core
{
	public class PS4WebAPI : object
	{
		private static object m_lock;
		private static int s_SceHttpMemoryPoolStats_NativeSize;
		public const string contentTypeJSON = "application/json; charset=utf-8";
		public const string httpHeaderFieldCacheControl = "Cache-Control";
		public PS4WebAPI() { }
		private static int RefreshUserWebAPIContext() { return default; }
		private static int OnUserServiceLogin(int sceUserServiceUserId) { return default; }
		private static int OnUserServiceLogout(int sceUserServiceUserId) { return default; }
		private static int Initialize() { return default; }
		private static int CreateGameSession(global::System.Text.StringBuilder sessionID, int playerCount, ulong roomID, string sessionName, string sessionStatus, string sessionPrivacy, string sessionLockFlag, byte[] imageBuffer, int imageBufferSize) { return default; }
		private static int LeaveGameSession(string sessionID) { return default; }
		private static int JoinGameSession(string sessionID) { return default; }
		private static int InviteToSession(string sessionID, string invitationMessage, string[] psnIDs, int psnIDsSize) { return default; }
		private static int NpWebApiGetSession(string session_id, global::System.IntPtr sessionResult) { return default; }
		private static int UpdateGameSessionData(string sessionID, string sessionPrivacy, string sessionName, string sessionStatus, int sessionMaxUser, string sessionLockFlag) { return default; }
		private static int GetInvitations() { return default; }
		private static int GetNumInvitations() { return default; }
		private static global::System.IntPtr GetInvitationID(int idx) { return default; }
		private static int GetInvitationUsedFlag(int idx) { return default; }
		private static global::System.IntPtr GetInvitationOnlineId(int idx) { return default; }
		private static global::System.IntPtr GetInvitationSessionId(int idx) { return default; }
		private static global::System.IntPtr GetInvitationReceivedDate(int idx) { return default; }
		private static global::System.IntPtr GetInvitationUpdateDate(int idx) { return default; }
		private static int GetInvitationExpiredFlag(int idx) { return default; }
		private static int GetHttpMemoryPoolStats(global::System.IntPtr stats) { return default; }
		private static int CreateRequest(string apiGroup, string apiPath, int httpMethod, string contentType, uint contentLen, ref long pRequestID) { return default; }
		private static int SendRequest(long requestID, global::System.Text.StringBuilder pErrorBuf, int errorBufSize, global::System.Text.StringBuilder pContent, int contentSizeBytes) { return default; }
		private static int ReadData(long requestID, global::System.IntPtr pData, int dataSize) { return default; }
		private static int DeleteRequest(long requestID) { return default; }
		private static int GetHttpResponseHeaderValue(long requestId, string pFieldName, global::System.Text.StringBuilder pValue, int valueSize) { return default; }
		public static int Run_RefreshUserWebAPIContext() { return default; }
		public static int Run_OnUserServiceLogin(int sceUserServiceUserId) { return default; }
		public static int Run_OnUserServiceLogout(int sceUserServiceUserId) { return default; }
		public static int Run_Initialize() { return default; }
		public static int CreateGameSession(global::System.Text.StringBuilder sessionID, int playerCount, ulong roomID, string sessionName, string sessionStatus, string sessionPrivacy, string sessionLockFlag, byte[] imageBuffer) { return default; }
		public static int Run_LeaveGameSession(string sessionID) { return default; }
		public static int Run_JoinGameSession(string sessionID) { return default; }
		public static int Run_InviteToSession(string sessionID, string invitationMessage, string[] psnIDs, int psnIDsSize) { return default; }
		public static int Run_NpWebApiGetSession(string sessionID, global::System.IntPtr sessionData) { return default; }
		public static int Run_UpdateGameSessionData(string sessionID, string sessionPrivacy, string sessionName, string sessionStatus, int sessionMaxUser, string sessionLockFlag) { return default; }
		public static int Run_GetInvitations() { return default; }
		public static int Run_GetNumInvitations() { return default; }
		public static global::System.IntPtr Run_GetInvitationID(int idx) { return default; }
		public static int Run_GetInvitationUsedFlag(int idx) { return default; }
		public static global::System.IntPtr Run_GetInvitationOnlineId(int idx) { return default; }
		public static global::System.IntPtr Run_GetInvitationSessionId(int idx) { return default; }
		public static global::System.IntPtr Run_GetInvitationReceivedDate(int idx) { return default; }
		public static global::System.IntPtr Run_GetInvitationUpdateDate(int idx) { return default; }
		public static int Run_GetInvitationExpiredFlag(int idx) { return default; }
		public static int Run_GetHttpMemoryPoolStats(global::System.IntPtr stats) { return default; }
		public static int Run_CreateRequest(string apiGroup, string apiPath, int httpMethod, string contentType, uint contentLen, ref long pRequestID) { return default; }
		public static int Run_SendRequest(long requestID, global::System.Text.StringBuilder pErrorBuf, int errorBufSize, global::System.Text.StringBuilder pContent, int contentSizeBytes) { return default; }
		public static int Run_ReadData(long requestID, global::System.IntPtr pData, int dataSize) { return default; }
		public static int Run_DeleteRequest(long requestID) { return default; }
		public static int Run_GetHttpResponseHeaderValue(long requestId, string pFieldName, global::System.Text.StringBuilder pValue, int valueSize) { return default; }
		public static string MarshalString(global::System.IntPtr ptr) { return default; }
		public static void PrintHTTPStats() { }

		public struct SceHttpMemoryPoolStats
		{
			public ulong poolSize;
			public ulong maxInuseSize;
			public ulong currentInuseSize;
			public int reserved;
		}

		public enum SceNpWebApiHttpMethod : int
		{
			SCE_NP_WEBAPI_HTTP_METHOD_GET = 0,
			SCE_NP_WEBAPI_HTTP_METHOD_POST = 1,
			SCE_NP_WEBAPI_HTTP_METHOD_PUT = 2,
			SCE_NP_WEBAPI_HTTP_METHOD_DELETE = 3,
		}
	}
}
