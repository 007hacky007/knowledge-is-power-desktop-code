// PS4 native layer replaced by a managed no-op stand-in (desktop port).
public class PS4OnlineManager : global::UnityEngine.MonoBehaviour, global::Wish.Core.IOnlineManager, global::IJSONHandler
{
	private static global::PS4OnlineManager m_instance;
	public int maxSlot;
	public bool guiLogDisplay;
	public bool logVerbose;
	public bool guiStateDisplay;
	public float matchingTimeoutSec;
	private uint m_createJoinRoomAssignedReqId;
	private uint m_getWorldInfoAssignedReqId;
	private uint m_searchRoomsAssignedReqId;
	private uint m_joinRoomAssignedReqId;
	private uint m_leaveRoomAssignedReqId;
	private uint m_getRoomMemberDataInternalAssignedReqId;
	private uint m_setRoomDataExternalAssignedReqId;
	private bool m_setRoomDataExternalRequested;
	private uint m_setRoomDataInternalAssignedReqId;
	private bool m_setRoomDataInternalRequested;
	private const int s_maxLogStrings = 40;
	private uint m_worldId;
	private ushort m_serverId;
	private ulong m_roomId;
	private object m_roomIdLock;
	private bool m_isRoomOwner;
	private bool m_wasRoomOwner;
	private float m_stateTimeSec;
	private bool m_activeLastFrame;
	private bool m_gameActive;
	private global::System.Collections.Generic.List<global::PS4OnlineManager.RoomResult> m_roomResults;
	private global::PS4RoomPeerComms m_roomPeerComms;
	private global::System.Collections.Generic.List<global::PS4OnlineManager.RoomMember> m_currentRoomMembers;
	private global::Wish.Core.TypeFactory m_factory;
	private global::Wish.Core.ContextManager m_contextManager;
	private global::PS4OnlineManager.State m_state;
	private global::System.IntPtr m_contextCallbackData;
	private global::System.IntPtr m_worldData;
	private global::System.IntPtr m_createJoinedRoomData;
	private global::System.IntPtr m_joinedRoomData;
	private global::System.IntPtr m_roomSearchResult;
	private global::System.IntPtr m_requestErr;
	private global::System.IntPtr m_signalingEventData;
	private global::System.IntPtr m_leaveRoomResponse;
	private global::System.IntPtr m_roomEvent;
	private global::System.IntPtr m_roomEventUpdateInfo;
	private global::System.IntPtr m_roomMemberUpdateInfo;
	private global::System.IntPtr m_getRoomMemberDataInternal;
	private global::System.Collections.Generic.List<string> m_peerUIDs;
	public PS4OnlineManager() { }
	public void Initialise() { }
	private global::Wish.Core.IOnlineManagerCommon m_portCommonManager;
	// offline desktop port: the game's own no-op common manager (DummyOnlineManager) stands in for the PSN one
	public global::Wish.Core.IOnlineManagerCommon GetCommonManager() { if (m_portCommonManager == null) { m_portCommonManager = new global::DummyOnlineManager.DummyOnlineManagerCommon(); } return m_portCommonManager; }
	public void StartHosting(global::Wish.Core.PS4Matching2.SceNpMatching2RoomSearchableIntAttrExternalID attrID1, uint attrValue1, global::Wish.Core.PS4Matching2.SceNpMatching2RoomSearchableIntAttrExternalID attrID2, uint attrValue2, bool hidden) { }
	public void StartHosting(global::Wish.Core.PS4Matching2.SceNpMatching2RoomSearchableIntAttrExternalID attrID, uint attrValue, bool hidden) { }
	public void StartHosting(bool hidden) { }
	public void SearchForRooms(global::Wish.Core.PS4Matching2.SceNpMatching2Operator op1, global::Wish.Core.PS4Matching2.SceNpMatching2RoomSearchableIntAttrExternalID attrID1, uint attrValue1, global::Wish.Core.PS4Matching2.SceNpMatching2RoomSearchableIntAttrExternalID attrID2, global::System.Collections.Generic.List<uint> attr2ExcludedValues) { }
	public void SearchForRooms(global::Wish.Core.PS4Matching2.SceNpMatching2Operator op1, global::Wish.Core.PS4Matching2.SceNpMatching2RoomSearchableIntAttrExternalID attrID1, uint attrValue1, global::Wish.Core.PS4Matching2.SceNpMatching2Operator op2, global::Wish.Core.PS4Matching2.SceNpMatching2RoomSearchableIntAttrExternalID attrID2, uint attrValue2) { }
	public void SearchForRooms(global::Wish.Core.PS4Matching2.SceNpMatching2Operator op, global::Wish.Core.PS4Matching2.SceNpMatching2RoomSearchableIntAttrExternalID attrID, uint attrValue) { }
	public void SearchForRooms() { }
	public global::System.Collections.Generic.List<global::PS4OnlineManager.RoomResult> GetRoomSearchResults() { return new global::System.Collections.Generic.List<global::PS4OnlineManager.RoomResult>(); }
	public void JoinGame(ulong roomId) { }
	public void LeaveOnlineGame() { }
	public int GetPeerUIDCount() { return default; }
	public void GetAllPeerUIDs(global::System.Collections.Generic.List<string> outPeerUIDs) { }
	public void GetPeerUIDs(global::System.Collections.Generic.List<string> outPeerUIDs, bool includePeerGuests = false) { }
	public global::System.Collections.Generic.List<string> GetPeerUIDs(bool includePeerGuests = false) { return new global::System.Collections.Generic.List<string>(); }
	public bool GetIsPeerConnected(string peerUID) { return default; }
	private void OnLeaveOnlineGame() { }
	public int GetRoomPeerCommsIdxFromPeerUID(string peerUID) { return default; }
	private int GetPeerMemberIDFromPeerUID(string peerUID) { return default; }
	public bool TryStartDataSend(string peerUID, byte[] data, int startIdx, int len) { return default; }
	private bool TryGetStat(string peerUID, int statCode, ref uint stat) { return default; }
	public bool TryGetStat_RTT(string peerUID, ref uint rtt) { return default; }
	public bool TryGetStat_Bandwidth(string peerUID, ref uint bandwidth) { return default; }
	public bool TryGetStat_PacketLoss(string peerUID, ref uint packetLoss) { return default; }
	public bool TryGetRudpContextStatus(string peerUID, ref global::Wish.Core.PS4Rudp.SceRudpContextStatus contextStatus) { return default; }
	public void SaveLogString(object msg) { }
	public void SaveErrorString(object msg) { }
	public string GetPeerUIDFromNpOnlineId(string npOnlineId) { return default; }
	public string GetPeerUIDFromNpAccountId(ulong npAccountId) { return default; }
	public string GetNpOnlineIdFromPeerUID(string peerUID) { return default; }
	public string GetNpOnlineIdFromNpAccountId(ulong npAccountId) { return default; }
	public global::System.Nullable<ulong> GetNpAccountIdFromPeerUID(string peerUID) { return default; }
	public void CacheIDMapping(ulong npAccountId, string npOnlineId) { }
	public string GetPeerUIDFromRoomPeerCommsIdx(int roomPeerCommsIdx) { return default; }
	private void Awake() { if (m_instance == null) { m_instance = this; } }
	private void LoadAndInitModules() { }
	public void LoadModules() { }
	private void DestroyContext() { }
	private void DoStart() { }
	private void Start() { }
	private void OnConnectionStateChange(global::Wish.Core.PS4SceNetCtl.NetCtlState oldState, global::Wish.Core.PS4SceNetCtl.NetCtlState newState) { }
	private void OnWentOnline() { }
	public void LogState() { }
	private void Update() { }
	private void StateUpdate() { }
	private void ProcessContextCallbackData() { }
	private void NotifyAllPeersDisconnected() { }
	private void ProcessWorldInfoData() { }
	private void ProcessCreateJoinedRoomData() { }
	private void ProcessJoinedRoomData() { }
	private void ProcessRoomSearchResult() { }
	private void ProcessRequestErr() { }
	private void ProcessRequestSuccess() { }
	private global::PS4OnlineManager.RoomMember FindRoomMemberWithGamePeerUID(string gamePeerUID) { return default; }
	private global::PS4OnlineManager.RoomMember FindRoomMember(ushort peerMemberId) { return default; }
	private global::PS4OnlineManager.RoomMember FindRoomMemberWithNpAccountId(ulong npAccountId) { return default; }
	private global::PS4OnlineManager.RoomMember FindOrAddRoomMember(ushort peerMemberId) { return default; }
	private void RequestIDsForRoomMember(global::PS4OnlineManager.RoomMember member) { }
	private bool RemoveRoomMember(ushort peerMemberId) { return default; }
	private void ProcessSignalingEventData() { }
	private void NotifyEventsAndRemoveRoomMember(ushort peerMemberID) { }
	private void ConnectRoomMember(int newPeerIdx, global::PS4OnlineManager.RoomMember roomMember) { }
	private void SendPeerIDsMessage(string guestPeerUID) { }
	private void ProcessLeaveRoomResponse() { }
	private void ProcessRoomEvent_Data() { }
	private void ProcessRoomEvent_UpdateInfo_Data() { }
	private void ProcessRoomEvent_RoomMemberUpdateInfo_Data() { }
	private void ProcessGetRoomMemberDataInternalResults() { }
	private bool DoGetWorldInfo() { return default; }
	private bool DoCreateJoinRoom(bool hidden) { return default; }
	private bool DoCreateJoinRoom() { return default; }
	private bool DoCreateJoinRoom(global::Wish.Core.PS4Matching2.SceNpMatching2RoomSearchableIntAttrExternalID attrID, uint attrValue, bool hidden) { return default; }
	private bool DoCreateJoinRoom(global::Wish.Core.PS4Matching2.SceNpMatching2RoomSearchableIntAttrExternalID attrID1, uint attrValue1, global::Wish.Core.PS4Matching2.SceNpMatching2RoomSearchableIntAttrExternalID attrID2, uint attrValue2, bool hidden) { return default; }
	private bool DoCreateJoinRoom(global::System.IntPtr roomSearchableIntAttrExternal, ulong roomSearchableIntAttrExternalNum, bool hidden) { return default; }
	private bool DoSearchRooms(global::Wish.Core.PS4Matching2.SceNpMatching2Operator op1, global::Wish.Core.PS4Matching2.SceNpMatching2RoomSearchableIntAttrExternalID attrID1, uint attrValue1, global::Wish.Core.PS4Matching2.SceNpMatching2Operator op2, global::Wish.Core.PS4Matching2.SceNpMatching2RoomSearchableIntAttrExternalID attrID2, uint attrValue2) { return default; }
	private bool DoSearchRooms(global::Wish.Core.PS4Matching2.SceNpMatching2Operator op1, global::Wish.Core.PS4Matching2.SceNpMatching2RoomSearchableIntAttrExternalID attrID1, uint attrValue1, global::Wish.Core.PS4Matching2.SceNpMatching2RoomSearchableIntAttrExternalID attrID2, global::System.Collections.Generic.List<uint> attr2ExcludedValues) { return default; }
	private bool DoSearchRooms(global::Wish.Core.PS4Matching2.SceNpMatching2Operator op, global::Wish.Core.PS4Matching2.SceNpMatching2RoomSearchableIntAttrExternalID attrID, uint attrValue) { return default; }
	private bool DoSearchRooms() { return default; }
	private bool DoSearchRooms(global::System.IntPtr intFilter, ulong intFilterNum) { return default; }
	private bool DoJoinRoom(ulong roomId) { return default; }
	private bool DoLeaveRoom() { return default; }
	private void OnDestroy() { }
	private void OnApplicationQuit() { }
	private void OnBufferReceived(byte[] data, int dataLen, int roomPeerCommsIdx) { }
	public bool HandleJSON(global::System.Type messageType, string json, string senderPlayerUID) { return default; }
	private void HandleOnlineRoomPeerIDsMessage(global::OnlineRoomPeerIDsMessage message, string senderPlayerUID) { }
	public string GetOwnPeerUID() { return default; }
	public void LogRoomMembers() { }
	private void OnContextStartOver() { }
	public void SetSendDelayDelegate(string peerUID, global::RudpPeer.PickSendDelayDelegate sendDelay) { }
	private void SanityCheckRoomMembers() { }
	public bool SetRoomDataExternal(global::Wish.Core.PS4Matching2.SceNpMatching2RoomSearchableIntAttrExternalID attrID, uint attrVal) { return default; }
	public bool SetRoomHidden(bool hidden) { return default; }
	public global::OnlineManagerCommon _commonManager { private get; set; }
	public global::Wish.Core.IDMapper _idMapper { private get; set; }
	public bool Started { get { return default; } }
	public bool ManualLeave { get { return default; } set { } }
	public static global::PS4OnlineManager Instance { get { if (m_instance == null) { global::UnityEngine.GameObject go = new global::UnityEngine.GameObject("PS4OnlineManager (offline)"); global::UnityEngine.Object.DontDestroyOnLoad(go); m_instance = go.AddComponent<global::PS4OnlineManager>(); } return m_instance; } private set { m_instance = value; } }
	public bool Ready { get { return default; } }
	public bool IsOnlineGameActive { get { return default; } }
	public bool IsHost { get { return default; } }
	public static ulong RoomID { get { return default; } }
	public static event global::PS4OnlineManager.BufferReceivedDelegate BufferReceived;
	public event global::Wish.Core.OnlinePlatform.GuestConnectedDelegate OnGuestConnect;
	public event global::Wish.Core.OnlinePlatform.GuestConnectedDelegate OnPeerGuestConnect;
	public event global::Wish.Core.OnlinePlatform.GuestConnectedDelegate OnGuestDisconnect;
	public event global::Wish.Core.OnlinePlatform.HostConnectedDelegate OnHostConnect;
	public event global::Wish.Core.OnlinePlatform.HostConnectedDelegate OnHostDisconnect;
	public event global::Wish.Core.OnlinePlatform.GuestConnectedDelegate OnPeerGuestDisconnect;
	public event global::Wish.Core.OnlinePlatform.OnlineEventDelegate OnSessionClosed;
	public event global::Wish.Core.OnlinePlatform.OnlineEventDelegate OnTimeout;
	public event global::Wish.Core.OnlinePlatform.OnlineEventDelegate OnAllPeersDisconnect;
	public event global::PS4OnlineManager.OnRequestErrorDelegate OnRequestError;
	public event global::Wish.Core.OnlinePlatform.OnlineStateChangeDelegate OnOnlineStateChange;
	public event global::PS4OnlineManager.OnRequestSuccess OnSetRoomDataInternalSuccess;
	public event global::PS4OnlineManager.OnRequestSuccess OnSetRoomDataExternalSuccess;

	public delegate void BufferReceivedDelegate(byte[] data, int dataLen, int commsIdx);

	public delegate void OnRequestErrorDelegate(global::Wish.Core.PS4Matching2.Matching2ServerError errorCode);

	public delegate void OnRequestSuccess();

	public class RoomResult : object
	{
		public ulong roomId;
		public string ownerId;
		public ulong ownerNpAccountId;
		public RoomResult() { }
	}

	private sealed class RoomMember : object, global::Wish.Core.IPoolItem
	{
		public global::System.Nullable<ulong> sceNpAccountId;
		public ushort peerMemberId;
		public string gamePeerUID;
		public int roomPeerCommsIdx;
		public RoomMember() { }
		public void Reset() { }
	}

	private enum State : int
	{
		NotStarted = 0,
		WantStart = 1,
		WaitForContextStart = 2,
		GetWorldInfo = 3,
		WaitForGetWorldInfo = 4,
		Ready = 5,
		WaitForCreateJoinRoom = 6,
		WaitForSearchRooms = 7,
		WaitForJoinRoom = 8,
		WaitForLeaveRoom = 9,
	}
}
