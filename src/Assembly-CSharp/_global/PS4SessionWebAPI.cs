// PS4 native layer replaced by a managed no-op stand-in (desktop port).
public class PS4SessionWebAPI : global::Wish.Core.Singleton<global::PS4SessionWebAPI>
{
	public global::UnityEngine.Texture2D m_SessionInvitationImage;
	private byte[] m_JPGEncodedSessionInvitationImage;
	private object m_JPGEncodedSessionInvitationImageLock;
	private global::System.Threading.Thread m_SessionRequestThread;
	private global::System.Threading.Semaphore m_SessionRequestSem;
	private bool m_TerminateThread;
	private bool m_ThreadRunning;
	private bool m_error;
	private global::System.Collections.Generic.Queue<global::PS4SessionWebAPI.Session_Request> m_SessionRequestQueue;
	private object m_SessionRequestQueueLock;
	public static global::System.Collections.Generic.List<string> SessionStatusStrings;
	public static object SessionStatusStrings_lock;
	public static global::System.Collections.Generic.List<string> SessionNameStrings;
	public static object SessionNameStrings_lock;
	public static global::System.Collections.Generic.List<string> SessionPrivacyStrings;
	public static object SessionPrivacyStrings_lock;
	private global::PS4SessionWebAPI.SessionInfo m_SessionInfo;
	public object m_SessionInfoLock;
	private bool m_SessionActive;
	private bool m_triggerSessionUpdatedEvent;
	private global::System.IntPtr m_sessionResult;
	private global::PS4SessionWebAPI.SessionInfo m_newSessionInfo;
	private string[] m_autoInvitePSNIDs;
	private int m_autoInvitePSNIDsNum;
	private string m_autoInviteMessage;
	private object m_autoInviteLock;
	public bool s_DEBUG_fakeError;
	public PS4SessionWebAPI() { }
	public void SetInfoNotUpdated() { }
	private void Awake() { base.Awake(this); }
	private void Start() { }
	public void SetSessionStatus(global::PS4SessionWebAPI.Session_Status status) { }
	public void SetSessionPrivacy(global::PS4Session.Session_Privacy privacy) { }
	public global::PS4Session.Session_Privacy GetSessionPrivacy() { return default; }
	public void LockSession(bool lockSession) { }
	public bool GetSessionLocked() { return default; }
	public void AddSessionRequestAsync(global::PS4SessionWebAPI.Session_Request request) { }
	public void SetSessionID(string sessionID) { }
	public void SetSessionIDIfNotSet(string sessionID) { }
	public string GetSessionID() { return default; }
	public void InitSessionInfo(global::PS4SessionWebAPI.Session_Name session_Name, global::PS4SessionWebAPI.Session_Status session_Status, global::PS4Session.Session_Privacy session_Privacy, int session_MaxUser, bool session_LockFlag) { }
	public string GetSessionPrivacyText() { return default; }
	public void ResetSessionInfo() { }
	public ulong GetRoomID() { return default; }
	public bool GetSessionInfoUpdated() { return default; }
	public void SetAutoInviteData(global::Wish.Core.SceNpPlayTogetherInvitee[] ids, int numIDs, string message) { }
	private void SessionRequestThreadBody() { }
	private void EndWorkerThread() { }
	private void OnApplicationQuit() { }
	private void OnDestroy() { }
	private void Update() { }
	public static void GetSessionData(global::System.IntPtr pData, global::PS4SessionWebAPI.SessionInfo sessionInfo) { }
	public bool SessionActive { get { return default; } set { } }
	public bool Busy { get { return default; } }
	public bool Error { get { return default; } }
	public static event global::PS4SessionWebAPI.SessionUpdatedDelegate SessionUpdated;

	public delegate void SessionUpdatedDelegate();

	public enum Session_Request : int
	{
		CREATE = 0,
		LEAVE = 1,
		JOIN = 2,
		UPDATE = 3,
		GET = 4,
		AUTOINVITE = 5,
		GETINVITATIONS = 6,
	}

	public enum Session_Status : int
	{
		InTheLobby = 0,
		SettingUpGame = 1,
		InGame = 2,
	}

	public enum Session_Name : int
	{
		OnlinePartySession = 0,
	}

	public class SessionInfo : object
	{
		private string sessionID;
		private global::System.Text.StringBuilder sessionIDBuilder;
		private global::PS4SessionWebAPI.Session_Name sessionName;
		private global::PS4SessionWebAPI.Session_Status sessionStatus;
		private global::PS4Session.Session_Privacy sessionPrivacy;
		private int sessionMaxUser;
		private bool sessionLockFlag;
		private global::System.Collections.Generic.List<string> sessionMembers;
		private ulong roomID;
		public bool sessionInfoUpdated;
		public SessionInfo() { }
		public SessionInfo(global::PS4SessionWebAPI.SessionInfo other) { }
		public void CopyFrom(global::PS4SessionWebAPI.SessionInfo other) { }
		public void Init(global::PS4SessionWebAPI.Session_Name session_Name, global::PS4SessionWebAPI.Session_Status session_Status, global::PS4Session.Session_Privacy session_Privacy, int session_MaxUser, bool session_LockFlag) { }
		public global::System.Text.StringBuilder SessionIDBuilder { get { return default; } set { } }
		public string SessionID { get { return default; } set { } }
		public global::PS4SessionWebAPI.Session_Name SessionName { get { return default; } set { } }
		public global::PS4SessionWebAPI.Session_Status SessionStatus { get { return default; } set { } }
		public global::PS4Session.Session_Privacy SessionPrivacy { get { return default; } set { } }
		public int SessionMaxUser { get { return default; } set { } }
		public bool SessionLockFlag { get { return default; } set { } }
		public string SessionPrivacyText { get { return default; } }
		public ulong RoomID { get { return default; } set { } }
	}

	public struct SessionResult
	{
		public string sessionType;
		public string sessionPrivacy;
		public int sessionMaxUser;
		public string sessionName;
		public string sessionStatus;
		public long sessionCreateTime;
		public string creatorOnlineID;
		public string creatorAccountID;
		public string onlineID_slot_1;
		public string accountID_slot_1;
		public string onlineID_slot_2;
		public string accountID_slot_2;
		public string onlineID_slot_3;
		public string accountID_slot_3;
		public string onlineID_slot_4;
		public string accountID_slot_4;
		public string onlineID_slot_5;
		public string accountID_slot_5;
		public string onlineID_slot_6;
		public string accountID_slot_6;
		public int members_cnt;
		public int sessionLockFlag;
		public ulong roomID;
	}
}
