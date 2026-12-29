// PS4 native layer replaced by a managed no-op stand-in (desktop port).
public class PS4Session : global::Wish.Core.Singleton<global::PS4Session>, global::Wish.Core.IPS4Session
{
	private static string s_allowedHostsFilePath;
	private global::PS4Session.InvitationData m_InvitationData;
	private bool m_PrevSessionBusyState;
	private bool m_SendUpdateSessionOnlineMessage;
	private static bool m_onlineManagerTimeout;
	private static int m_onlineManagerRequestErrorCode;
	private static bool m_userCancelledMessage;
	private static int m_progressMsgID = -1;
	private string m_JoinMessage;
	private string m_FriendSelectionMessage;
	private bool m_creatingSession;
	private bool m_joiningSession;
	private bool m_leavingSession;
	private bool m_invitingFriends;
	private bool m_creatingAndAutoInviting;
	private bool m_DEBUG_autoJoining;
	private bool m_DEBUG_autoInviting;
	private bool m_changingSearchability;
	private bool m_joiningRoomSilent;
	private bool m_tryingToPlayWithRandoms;
	private bool m_changingRoomTargetNumPlayers;
	private global::UnityEngine.Coroutine m_runningCoroutine;
	private static float s_getOnlineManagerReadyTimeoutSec;
	private bool m_gettingOnlineManagerReady;
	private float m_timeUntilOnlineManagerReadyTimeoutSec;
	private string m_onlineManagerReadyTimeoutMsgKey;
	private bool m_requireOnline;
	private global::System.Action m_sessionDataUpdated;
	private global::System.Action m_sessionDataGot;
	private global::System.Action m_sessionLeft;
	private bool m_roomSearchable;
	private bool m_setRoomDataInternalSuccessFlag;
	private bool m_setRoomDataExternalSuccessFlag;
	private bool m_kickedFlag;
	private global::System.Collections.Generic.List<uint> m_roomNumPlayersExcludedFromSearch;
	private uint m_roomNumPlayersAttribute;
	private const global::Wish.Core.PS4Matching2.SceNpMatching2RoomSearchableIntAttrExternalID s_roomNumPlayersSearchAttributeID = (global::Wish.Core.PS4Matching2.SceNpMatching2RoomSearchableIntAttrExternalID)81;
	private const global::Wish.Core.PS4Matching2.SceNpMatching2RoomSearchableIntAttrExternalID s_languageSearchAttributeID = (global::Wish.Core.PS4Matching2.SceNpMatching2RoomSearchableIntAttrExternalID)77;
	private global::System.Collections.Generic.List<ulong> m_peerPSNIDs;
	private global::System.Collections.Generic.List<global::PS4OnlineManager.RoomResult> _roomResults;
	private global::System.Collections.Generic.List<ulong> _roomsTried;
	public PS4Session() { }
	private void Awake() { base.Awake(this); }
	private void Start() { }
	private void OnSetRoomDataInternalSuccess() { }
	private void OnSetRoomDataExternalSuccess() { }
	private global::System.Collections.IEnumerator UpdateSessionData() { yield break; }
	public void InviteFriends() { }
	private global::System.Collections.IEnumerator DoInviteFriends() { yield break; }
	public void CreateAndAutoInvite(global::Wish.Core.SceNpPlayTogetherInvitee[] psnIDs, int numIDs) { }
	public void DEBUG_AutoInvite(global::Wish.Core.SceNpPlayTogetherInvitee[] psnIDs, int numIDs) { }
	public void DEBUG_AutoJoin() { }
	private global::System.Collections.IEnumerator DoCreateAndAutoInvite(global::Wish.Core.SceNpPlayTogetherInvitee[] psnIDs, int numIDs) { yield break; }
	private bool OpenFriendListDialog() { return default; }
	private void OnFriendsSelected(int result, global::System.IntPtr userInfos, int count) { }
	public void CreateSession() { }
	private global::System.Collections.IEnumerator DoCreateSession() { yield break; }
	private global::System.Collections.IEnumerator DoLeaveSession() { yield break; }
	public void JoinSession(string sessionID) { }
	private global::System.Collections.IEnumerator DoJoinSession(string sessionID) { yield break; }
	private global::System.Collections.IEnumerator TerminateWithErrorDialog(string errorMsgKey) { yield break; }
	private global::System.Collections.IEnumerator GetSessionData(float delay = 0f) { yield break; }
	public void GetPS4SessionData() { }
	private void GuestConnectionCallback(string guestUID) { }
	private void GuestDisconnectionCallback(string guestUID) { }
	public void LeaveSession() { }
	private void OnTimeout() { }
	private void OnRequestError(global::Wish.Core.PS4Matching2.Matching2ServerError errorCode) { }
	private void SendUpdateSessionDataMessage() { }
	public void SendKickConsoleMessage(ulong onlineID) { }
	private void OnMsgDialogFinished(int msgID, global::Wish.Core.MsgDialog.DialogResult dialogResult, global::Wish.Core.MsgDialog.ButtonID buttonID) { }
	private void Update() { }
	public void TerminateCoroutine() { }
	private void CleanUpOnTerminate() { }
	public void LogState() { }
	private void LeaveSessionIfNotAlreadyLeaving() { }
	private global::System.Collections.IEnumerator GetPS4OnlineManagerReady(string timeoutMsgKey) { yield break; }
	public void ForceLeaveSession() { }
	public void ChangeSearchability(bool searchable) { }
	private global::System.Collections.IEnumerator DoChangeSearchability(bool searchable) { yield break; }
	private global::System.Collections.IEnumerator DoJoinRoomSilent(ulong roomID) { yield break; }
	public void TryToPlayWithRandoms() { }
	private global::System.Collections.IEnumerator DoTryToPlayWithRandoms() { yield break; }
	public void OnKicked() { }
	public bool GetShouldShowKickedMessage() { return default; }
	public bool GetShouldShowOfflineMessage() { return default; }
	private global::System.Collections.IEnumerator DoChangeRoomTargetNumPlayers(uint targetNum) { yield break; }
	public void ChangeRoomTargetNumPlayers(uint targetNum) { }
	public void SetRoomTargetNumPlayersSearchAllowed(uint players, bool searchAllowed) { }
	public bool GetRoomTargetNumPlayersSearchAllowed(uint players) { return default; }
	public uint GetRoomTargetNumPlayers() { return default; }
	public global::Wish.Core.InvitationDialog _invitationDialog { private get; set; }
	public bool CreatingSession { get { return default; } }
	public bool LeavingSession { get { return default; } }
	public bool InvitingFriends { get { return default; } }
	public bool JoiningSession { get { return default; } }
	public bool CreatingAndAutoInviting { get { return default; } }
	public bool DEBUG_AutoJoining { get { return default; } }
	public bool DEBUG_AutoInviting { get { return default; } }
	public bool ChangingSearchability { get { return default; } }
	public bool JoiningRoomSilent { get { return default; } }
	public bool TryingToPlayWithRandoms { get { return default; } }
	public bool ChangingRoomTargetNumPlayers { get { return default; } }
	public bool Busy { get { return default; } }
	public bool RoomSearchable { get { return default; } }
	public static event global::PS4Session.OnSessionBusy OnSessionBusyStateChange;
	public event global::PS4Session.OnInvitationSentDelegate OnInvitationSent;
	public event global::System.Action OnCreatedSession;
	public event global::System.Action SessionDataUpdated;
	public event global::System.Action SessionDataGot;
	public event global::System.Action SessionLeft;

	public class InvitationData : object
	{
		public bool m_RecievedData;
		public global::System.IntPtr m_NPAccountIds;
		public int m_Count;
		public InvitationData() { }
		public void Reset() { }
	}

	public delegate void OnSessionBusy(bool busy);

	public delegate void OnInvitationSentDelegate(int numPlayers);

	public enum Session_Privacy : int
	{
		Public = 0,
		Private = 1,
	}
}
