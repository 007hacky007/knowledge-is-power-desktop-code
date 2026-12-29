// PS4 native layer replaced by a managed no-op stand-in (desktop port).
namespace Wish.Core
{
	public class PS4Matching2 : object
	{
		public const int SCE_NP_ONLINEID_MAX_LENGTH = 16;
		public const uint SCE_NP_MATCHING2_INVALID_WORLD_ID = 0u;
		public const ushort SCE_NP_MATCHING2_INVALID_SERVER_ID = (ushort)0;
		public const ulong SCE_NP_MATCHING2_INVALID_ROOM_ID = 0UL;
		public const int SCE_NP_MATCHING2_SEARCH_ROOM_OPTION_WITH_NPID = 1;
		public const int SCE_NP_MATCHING2_SEARCH_ROOM_OPTION_NAT_TYPE_FILTER = 8;
		public const int SCE_NP_MATCHING2_SEARCH_ROOM_OPTION_RANDOM = 16;
		public const int SCE_NP_MATCHING2_RANGE_FILTER_MAX = 20;
		public const int SCE_NP_MATCHING2_PRESENCE_OPTION_DATA_SIZE = 16;
		public const int SCE_NP_MATCHING2_SIGNALING_CONN_INFO_RTT = 1;
		public const int SCE_NP_MATCHING2_SIGNALING_CONN_INFO_BANDWIDTH = 2;
		public const int SCE_NP_MATCHING2_SIGNALING_CONN_INFO_PEER_NP_ID = 3;
		public const int SCE_NP_MATCHING2_SIGNALING_CONN_INFO_PEER_ADDRESS = 4;
		public const int SCE_NP_MATCHING2_SIGNALING_CONN_INFO_MAPPED_ADDRESS = 5;
		public const int SCE_NP_MATCHING2_SIGNALING_CONN_INFO_PACKET_LOSS = 6;
		public const uint SCE_NP_MATCHING2_ROOM_FLAG_ATTR_OWNER_AUTO_GRANT = 2147483648u;
		public const uint SCE_NP_MATCHING2_ROOM_FLAG_ATTR_CLOSED = 1073741824u;
		public const uint SCE_NP_MATCHING2_ROOM_FLAG_ATTR_FULL = 536870912u;
		public const uint SCE_NP_MATCHING2_ROOM_FLAG_ATTR_HIDDEN = 268435456u;
		public const uint SCE_NP_MATCHING2_ROOM_FLAG_ATTR_GLOBAL_SEARCH_AVAILABLE = 134217728u;
		public const uint SCE_NP_MATCHING2_ROOM_FLAG_ATTR_NAT_TYPE_RESTRICTION = 67108864u;
		public const uint SCE_NP_MATCHING2_ROOM_FLAG_ATTR_PROHIBITIVE_MODE = 33554432u;
		public const uint SCE_NP_MATCHING2_ROOM_FLAG_ATTR_MULTI_USER_JOIN_MODE = 16777216u;
		public PS4Matching2() { }
		public static int Initialize(global::Wish.Core.PS4Matching2.SceNpMatching2InitializeParameter param) { return default; }
		public static int CreateJoinRoomA(ushort ctxId, ref global::Wish.Core.PS4Matching2.SceNpMatching2CreateJoinRoomRequestA reqParam, ref global::Wish.Core.PS4Matching2.SceNpMatching2RequestOptParam optParam, ref uint assignedReqId) { return default; }
		public static int GetWorldInfoList(ushort ctxId, ref global::Wish.Core.PS4Matching2.SceNpMatching2GetWorldInfoListRequest reqParam, ref global::Wish.Core.PS4Matching2.SceNpMatching2RequestOptParam optParam, ref uint assignedReqId) { return default; }
		public static int SearchRoom(ushort ctxId, ref global::Wish.Core.PS4Matching2.SceNpMatching2SearchRoomRequest reqParam, ref global::Wish.Core.PS4Matching2.SceNpMatching2RequestOptParam optParam, ref uint assignedReqId) { return default; }
		public static int JoinRoomA(ushort ctxId, ref global::Wish.Core.PS4Matching2.SceNpMatching2JoinRoomRequestA reqParam, ref global::Wish.Core.PS4Matching2.SceNpMatching2RequestOptParam optParam, ref uint assignedReqId) { return default; }
		public static int LeaveRoom(ushort ctxId, ref global::Wish.Core.PS4Matching2.SceNpMatching2LeaveRoomRequest reqParam, ref global::Wish.Core.PS4Matching2.SceNpMatching2RequestOptParam optParam, ref uint assignedReqId) { return default; }
		public static int SignalingGetConnectionInfoA_IPAndPort(ushort ctxId, ulong roomId, ushort memberId, ref string ip, ref ushort port) { return default; }
		public static int SignalingGetConnectionStatus_IPAndPort(ushort ctxId, ulong roomId, ushort memberId, ref string ip, ref ushort port) { return default; }
		public static int GetRoomMemberDataInternal(ushort ctxId, ref global::Wish.Core.PS4Matching2.SceNpMatching2GetRoomMemberDataInternalRequest reqParam, ref global::Wish.Core.PS4Matching2.SceNpMatching2RequestOptParam optParam, ref uint assignedReqId) { return default; }
		public static int SetRoomDataExternal(ushort ctxId, ref global::Wish.Core.PS4Matching2.SceNpMatching2SetRoomDataExternalRequest reqParam, ref global::Wish.Core.PS4Matching2.SceNpMatching2RequestOptParam optParam, ref uint assignedReqId) { return default; }
		public static int SetRoomDataExternal(ushort ctxId, ulong roomId, global::Wish.Core.PS4Matching2.SceNpMatching2RoomSearchableIntAttrExternalID attrID, uint attrValue, ref uint assignedReqId) { return default; }
		public static int SetRoomDataInternal(ushort ctxId, ref global::Wish.Core.PS4Matching2.SceNpMatching2SetRoomDataInternalRequest reqParam, ref global::Wish.Core.PS4Matching2.SceNpMatching2RequestOptParam optParam, ref uint assignedReqId) { return default; }
		public static int SetRoomDataInternal(ushort ctxId, ulong roomID, uint flagFilter, uint flagAttr, ref uint assignedReqId) { return default; }
		public static int LoadModule() { return default; }
		public static int UnloadModule() { return default; }
		public static int Initialize(global::System.IntPtr param) { return default; }
		public static int Terminate() { return default; }
		public static int AbortContextStart(ushort ctxId) { return default; }
		public static int ContextStart(ushort ctxId, ulong timeout) { return default; }
		public static int ContextStop(ushort ctxId) { return default; }
		public static int CreateContextA(int serviceLabel, ref ushort ctxId) { return default; }
		public static int DestroyContext(ushort ctxId) { return default; }
		public static int RegisterContextCallback() { return default; }
		public static bool ContextCallbackData_GetAreAny() { return default; }
		public static bool ContextCallbackData_Get(global::System.IntPtr outItem) { return default; }
		public static bool ContextCallbackData_GetLostFlag() { return default; }
		public static void ContextCallbackData_ClearLostFlag() { }
		public static int RegisterRoomEventCallback() { return default; }
		public static bool RoomEvent_Data_GetAreAny() { return default; }
		public static bool RoomEvent_Data_Get(global::System.IntPtr outItem) { return default; }
		public static bool RoomEvent_Data_GetLostFlag() { return default; }
		public static void RoomEvent_Data_ClearLostFlag() { }
		public static bool RoomEvent_UpdateInfo_Data_GetAreAny() { return default; }
		public static bool RoomEvent_UpdateInfo_Data_Get(global::System.IntPtr outItem) { return default; }
		public static bool RoomEvent_UpdateInfo_Data_GetLostFlag() { return default; }
		public static void RoomEvent_UpdateInfo_Data_ClearLostFlag() { }
		public static bool RoomEvent_RoomMemberUpdateInfoA_Data_GetAreAny() { return default; }
		public static bool RoomEvent_RoomMemberUpdateInfoA_Data_Get(global::System.IntPtr outItem) { return default; }
		public static bool RoomEvent_RoomMemberUpdateInfoA_Data_GetLostFlag() { return default; }
		public static void RoomEvent_RoomMemberUpdateInfoA_Data_ClearLostFlag() { }
		public static int RegisterSignalingCallback(ushort ctxId) { return default; }
		public static bool SignalingEventData_GetAreAny() { return default; }
		public static bool SignalingEventData_Get(global::System.IntPtr outItem) { return default; }
		public static bool SignalingEventData_GetLostFlag() { return default; }
		public static void SignalingEventData_ClearLostFlag() { }
		public static bool GetRoomMemberDataInternalResult_GetAreAny() { return default; }
		public static bool GetRoomMemberDataInternalResult_Get(global::System.IntPtr outItem) { return default; }
		public static bool GetRoomMemberDataInternalResult_GetLostFlag() { return default; }
		public static void GetRoomMemberDataInternalResult_ClearLostFlag() { }
		public static int GetRoomMemberIdListLocal(ushort ctxId, ulong roomId, int sortMethod, byte[] memberId, ulong memberIdNum) { return default; }
		public static int GetRoomPasswordLocal(ushort ctxId, ulong roomId, byte[] withPassword, byte[] roomPassword) { return default; }
		public static int GetServerId(ushort ctxId, ref ushort serverId) { return default; }
		public static int GetSignalingOptParamLocal(ushort ctxId, ulong roomId, byte[] signalingOptParam) { return default; }
		public static int CreateJoinRoomA(ushort ctxId, global::System.IntPtr reqParam, global::System.IntPtr optParam, ref uint assignedReqId) { return default; }
		public static int GetLobbyInfoList(ushort ctxId, byte[] reqParam, byte[] optParam, byte[] assignedReqId) { return default; }
		public static int GetLobbyMemberDataInternal(ushort ctxId, byte[] reqParam, byte[] optParam, byte[] assignedReqId) { return default; }
		public static int GetLobbyMemberDataInternalList(ushort ctxId, byte[] reqParam, byte[] optParam, byte[] assignedReqId) { return default; }
		public static int GetRoomDataExternalList(ushort ctxId, byte[] reqParam, byte[] optParam, byte[] assignedReqId) { return default; }
		public static int GetRoomDataInternal(ushort ctxId, byte[] reqParam, byte[] optParam, byte[] assignedReqId) { return default; }
		public static int GetRoomMemberDataExternalList(ushort ctxId, byte[] reqParam, byte[] optParam, byte[] assignedReqId) { return default; }
		public static int GetRoomMemberDataInternal(ushort ctxId, global::System.IntPtr reqParam, global::System.IntPtr optParam, ref uint assignedReqId) { return default; }
		public static int GetUserInfoListA(ushort ctxId, byte[] reqParam, byte[] optParam, byte[] assignedReqId) { return default; }
		public static int GetWorldInfoList(ushort ctxId, global::System.IntPtr reqParam, global::System.IntPtr optParam, ref uint assignedReqId) { return default; }
		public static bool World_Data_GetAreAny() { return default; }
		public static bool World_Data_Get(global::System.IntPtr outItem) { return default; }
		public static bool World_Data_GetLostFlag() { return default; }
		public static void World_Data_ClearLostFlag() { }
		public static bool CreateJoinedRoom_Data_GetAreAny() { return default; }
		public static bool CreateJoinedRoom_Data_Get(global::System.IntPtr outItem) { return default; }
		public static bool CreateJoinedRoom_Data_GetLostFlag() { return default; }
		public static void CreateJoinedRoom_Data_ClearLostFlag() { }
		public static bool JoinedRoom_Data_GetAreAny() { return default; }
		public static bool JoinedRoom_Data_Get(global::System.IntPtr outItem) { return default; }
		public static bool JoinedRoom_Data_GetLostFlag() { return default; }
		public static void JoinedRoom_Data_ClearLostFlag() { }
		public static bool RoomSearchResult_GetAreAny() { return default; }
		public static bool RoomSearchResult_Get(global::System.IntPtr outItem) { return default; }
		public static bool RoomSearchResult_GetLostFlag() { return default; }
		public static void RoomSearchResult_ClearLostFlag() { }
		public static bool GetRoomSearchCompleteFlag() { return default; }
		public static void ClearRoomSearchCompleteFlag() { }
		public static bool LeaveRoomResponse_GetAreAny() { return default; }
		public static bool LeaveRoomResponse_Get(global::System.IntPtr outItem) { return default; }
		public static bool LeaveRoomResponse_GetLostFlag() { return default; }
		public static void LeaveRoomResponse_ClearLostFlag() { }
		public static bool RequestErr_GetAreAny() { return default; }
		public static bool RequestErr_Get(global::System.IntPtr outItem) { return default; }
		public static bool RequestErr_GetLostFlag() { return default; }
		public static void RequestErr_ClearLostFlag() { }
		public static bool RequestSuccess_GetAreAny() { return default; }
		public static bool RequestSuccess_Get(global::System.IntPtr outItem) { return default; }
		public static bool RequestSuccess_GetLostFlag() { return default; }
		public static void RequestSuccess_ClearLostFlag() { }
		public static int GrantRoomOwner(ushort ctxId, byte[] reqParam, byte[] optParam, byte[] assignedReqId) { return default; }
		public static int JoinLobby(ushort ctxId, byte[] reqParam, byte[] optParam, byte[] assignedReqId) { return default; }
		public static int JoinRoomA(ushort ctxId, global::System.IntPtr reqParam, global::System.IntPtr optParam, ref uint assignedReqId) { return default; }
		public static int KickoutRoomMember(ushort ctxId, byte[] reqParam, byte[] optParam, byte[] assignedReqId) { return default; }
		public static int LeaveLobby(ushort ctxId, byte[] reqParam, byte[] optParam, byte[] assignedReqId) { return default; }
		public static int LeaveRoom(ushort ctxId, global::System.IntPtr reqParam, global::System.IntPtr optParam, ref uint assignedReqId) { return default; }
		public static int SearchRoom(ushort ctxId, global::System.IntPtr reqParam, global::System.IntPtr optParam, ref uint assignedReqId) { return default; }
		public static int SendLobbyChatMessage(ushort ctxId, byte[] reqParam, byte[] optParam, byte[] assignedReqId) { return default; }
		public static int SendRoomChatMessage(ushort ctxId, byte[] reqParam, byte[] optParam, byte[] assignedReqId) { return default; }
		public static int SendRoomMessage(ushort ctxId, byte[] reqParam, byte[] optParam, byte[] assignedReqId) { return default; }
		public static int SetLobbyMemberDataInternal(ushort ctxId, byte[] reqParam, byte[] optParam, byte[] assignedReqId) { return default; }
		public static int SetRoomDataExternal(ushort ctxId, global::System.IntPtr reqParam, global::System.IntPtr optParam, ref uint assignedReqId) { return default; }
		public static int SetRoomDataInternal(ushort ctxId, global::System.IntPtr reqParam, global::System.IntPtr optParam, ref uint assignedReqId) { return default; }
		public static int SetRoomMemberDataInternal(ushort ctxId, byte[] reqParam, byte[] optParam, byte[] assignedReqId) { return default; }
		public static int SetSignalingOptParam(ushort ctxId, byte[] reqParam, byte[] optParam, byte[] assignedReqId) { return default; }
		public static int SetUserInfo(ushort ctxId, byte[] reqParam, byte[] optParam, byte[] assignedReqId) { return default; }
		public static int SignalingGetPeerNetInfo(ushort ctxId, ulong roomId, ushort roomMemberId, byte[] reqId) { return default; }
		public static int SignalingGetPingInfo(ushort ctxId, byte[] reqParam, byte[] optParam, byte[] assignedReqId) { return default; }
		public static int SignalingCancelPeerNetInfo(ushort ctxId, uint reqId) { return default; }
		public static int SignalingGetConnectionInfo(ushort ctxId, ulong roomId, ushort memberId, int code, byte[] connInfo) { return default; }
		public static int SignalingGetConnectionInfoA_uint32(ushort ctxId, ulong roomId, ushort memberId, int code, ref uint stat) { return default; }
		public static int SignalingGetConnectionStatus(ushort ctxId, ulong roomId, ushort memberId, byte[] connStatus, byte[] peerAddr, byte[] peerPort) { return default; }
		public static int SignalingGetConnectionInfoA_IPAndPort(ushort ctxId, ulong roomId, ushort memberId, global::System.IntPtr outConnectionInfo) { return default; }
		public static int SignalingGetConnectionStatus_IPAndPort(ushort ctxId, ulong roomId, ushort memberId, global::System.IntPtr outConnectionInfo) { return default; }
		public static int SignalingGetLocalNetInfo(byte[] netinfo) { return default; }
		public static int SignalingGetPeerNetInfoResult(ushort ctxId, uint reqId, byte[] netinfo) { return default; }

		public struct SceNpMatching2InitializeParameter
		{
			public ulong poolSize;
			public ulong cpuAffinityMask;
			public int threadPriority;
			public byte padding1;
			public byte padding2;
			public byte padding3;
			public byte padding4;
			public ulong threadStackSize;
			public ulong size;
			public ulong sslPoolSize;
		}

		public struct ContextCallbackData
		{
			public ushort ctxId;
			public ushort evnt;
			public byte eventCause;
			public int errorCode;
		}

		public struct RoomSearchResult
		{
			public ulong roomId;
			public global::Wish.Core.SceNpOnlineId ownerNpOnlineId;
			public ulong ownerNpAccountId;
		}

		public enum SceNpMatching2Event : int
		{
			SCE_NP_MATCHING2_REQUEST_EVENT_GET_WORLD_INFO_LIST = 2,
			SCE_NP_MATCHING2_REQUEST_EVENT_GET_ROOM_MEMBER_DATA_EXTERNAL_LIST = 3,
			SCE_NP_MATCHING2_REQUEST_EVENT_SET_ROOM_DATA_EXTERNAL = 4,
			SCE_NP_MATCHING2_REQUEST_EVENT_GET_ROOM_DATA_EXTERNAL_LIST = 5,
			SCE_NP_MATCHING2_REQUEST_EVENT_GET_LOBBY_INFO_LIST = 6,
			SCE_NP_MATCHING2_REQUEST_EVENT_SET_USER_INFO = 7,
			SCE_NP_MATCHING2_REQUEST_EVENT_GET_USER_INFO_LIST = 8,
			SCE_NP_MATCHING2_REQUEST_EVENT_CREATE_JOIN_ROOM = 257,
			SCE_NP_MATCHING2_REQUEST_EVENT_JOIN_ROOM = 258,
			SCE_NP_MATCHING2_REQUEST_EVENT_LEAVE_ROOM = 259,
			SCE_NP_MATCHING2_REQUEST_EVENT_GRANT_ROOM_OWNER = 260,
			SCE_NP_MATCHING2_REQUEST_EVENT_KICKOUT_ROOM_MEMBER = 261,
			SCE_NP_MATCHING2_REQUEST_EVENT_SEARCH_ROOM = 262,
			SCE_NP_MATCHING2_REQUEST_EVENT_SEND_ROOM_CHAT_MESSAGE = 263,
			SCE_NP_MATCHING2_REQUEST_EVENT_SEND_ROOM_MESSAGE = 264,
			SCE_NP_MATCHING2_REQUEST_EVENT_SET_ROOM_DATA_INTERNAL = 265,
			SCE_NP_MATCHING2_REQUEST_EVENT_GET_ROOM_DATA_INTERNAL = 266,
			SCE_NP_MATCHING2_REQUEST_EVENT_SET_ROOM_MEMBER_DATA_INTERNAL = 267,
			SCE_NP_MATCHING2_REQUEST_EVENT_GET_ROOM_MEMBER_DATA_INTERNAL = 268,
			SCE_NP_MATCHING2_REQUEST_EVENT_SET_SIGNALING_OPT_PARAM = 269,
			SCE_NP_MATCHING2_REQUEST_EVENT_JOIN_LOBBY = 513,
			SCE_NP_MATCHING2_REQUEST_EVENT_LEAVE_LOBBY = 514,
			SCE_NP_MATCHING2_REQUEST_EVENT_SEND_LOBBY_CHAT_MESSAGE = 515,
			SCE_NP_MATCHING2_REQUEST_EVENT_SEND_LOBBY_INVITATION = 516,
			SCE_NP_MATCHING2_REQUEST_EVENT_SET_LOBBY_MEMBER_DATA_INTERNAL = 517,
			SCE_NP_MATCHING2_REQUEST_EVENT_GET_LOBBY_MEMBER_DATA_INTERNAL = 518,
			SCE_NP_MATCHING2_REQUEST_EVENT_GET_LOBBY_MEMBER_DATA_INTERNAL_LIST = 519,
			SCE_NP_MATCHING2_REQUEST_EVENT_SIGNALING_GET_PING_INFO = 3585,
			SCE_NP_MATCHING2_ROOM_EVENT_MEMBER_JOINED = 4353,
			SCE_NP_MATCHING2_ROOM_EVENT_MEMBER_LEFT = 4354,
			SCE_NP_MATCHING2_ROOM_EVENT_KICKEDOUT = 4355,
			SCE_NP_MATCHING2_ROOM_EVENT_ROOM_DESTROYED = 4356,
			SCE_NP_MATCHING2_ROOM_EVENT_ROOM_OWNER_CHANGED = 4357,
			SCE_NP_MATCHING2_ROOM_EVENT_UPDATED_ROOM_DATA_INTERNAL = 4358,
			SCE_NP_MATCHING2_ROOM_EVENT_UPDATED_ROOM_MEMBER_DATA_INTERNAL = 4359,
			SCE_NP_MATCHING2_ROOM_EVENT_UPDATED_SIGNALING_OPT_PARAM = 4360,
			SCE_NP_MATCHING2_ROOM_MSG_EVENT_CHAT_MESSAGE = 8449,
			SCE_NP_MATCHING2_ROOM_MSG_EVENT_MESSAGE = 8450,
			SCE_NP_MATCHING2_LOBBY_EVENT_MEMBER_JOINED = 12801,
			SCE_NP_MATCHING2_LOBBY_EVENT_MEMBER_LEFT = 12802,
			SCE_NP_MATCHING2_LOBBY_EVENT_LOBBY_DESTROYED = 12803,
			SCE_NP_MATCHING2_LOBBY_EVENT_UPDATED_LOBBY_MEMBER_DATA_INTERNAL = 12804,
			SCE_NP_MATCHING2_LOBBY_MSG_EVENT_CHAT_MESSAGE = 16897,
			SCE_NP_MATCHING2_LOBBY_MSG_EVENT_INVITATION = 16898,
			SCE_NP_MATCHING2_SIGNALING_EVENT_DEAD = 20737,
			SCE_NP_MATCHING2_SIGNALING_EVENT_ESTABLISHED = 20738,
			SCE_NP_MATCHING2_SIGNALING_EVENT_NETINFO_RESULT = 20739,
			SCE_NP_MATCHING2_CONTEXT_EVENT_START_OVER = 28417,
			SCE_NP_MATCHING2_CONTEXT_EVENT_STARTED = 28418,
			SCE_NP_MATCHING2_CONTEXT_EVENT_STOPPED = 28419,
			SCE_NP_MATCHING2_REQUEST_EVENT_GET_ROOM_MEMBER_DATA_EXTERNAL_LIST_A = 28675,
			SCE_NP_MATCHING2_REQUEST_EVENT_GET_ROOM_DATA_EXTERNAL_LIST_A = 28677,
			SCE_NP_MATCHING2_REQUEST_EVENT_GET_USER_INFO_LIST_A = 28680,
			SCE_NP_MATCHING2_REQUEST_EVENT_CREATE_JOIN_ROOM_A = 28929,
			SCE_NP_MATCHING2_REQUEST_EVENT_JOIN_ROOM_A = 28930,
			SCE_NP_MATCHING2_REQUEST_EVENT_SEARCH_ROOM_A = 28934,
			SCE_NP_MATCHING2_REQUEST_EVENT_GET_ROOM_MEMBER_DATA_INTERNAL_A = 28940,
			SCE_NP_MATCHING2_REQUEST_EVENT_GET_LOBBY_MEMBER_DATA_INTERNAL_A = 29190,
			SCE_NP_MATCHING2_REQUEST_EVENT_GET_LOBBY_MEMBER_DATA_INTERNAL_LIST_A = 29191,
			SCE_NP_MATCHING2_ROOM_EVENT_MEMBER_JOINED_A = 33025,
			SCE_NP_MATCHING2_ROOM_EVENT_MEMBER_LEFT_A = 33026,
			SCE_NP_MATCHING2_ROOM_EVENT_UPDATED_ROOM_MEMBER_DATA_INTERNAL_A = 33031,
			SCE_NP_MATCHING2_ROOM_MSG_EVENT_CHAT_MESSAGE_A = 37121,
			SCE_NP_MATCHING2_ROOM_MSG_EVENT_MESSAGE_A = 37122,
			SCE_NP_MATCHING2_LOBBY_EVENT_MEMBER_JOINED_A = 41473,
			SCE_NP_MATCHING2_LOBBY_EVENT_MEMBER_LEFT_A = 41474,
			SCE_NP_MATCHING2_LOBBY_EVENT_UPDATED_LOBBY_MEMBER_DATA_INTERNAL_A = 41476,
			SCE_NP_MATCHING2_LOBBY_MSG_EVENT_CHAT_MESSAGE_A = 45569,
		}

		public enum EventCause : int
		{
			SCE_NP_MATCHING2_EVENT_CAUSE_LEAVE_ACTION = 1,
			SCE_NP_MATCHING2_EVENT_CAUSE_KICKOUT_ACTION = 2,
			SCE_NP_MATCHING2_EVENT_CAUSE_GRANT_OWNER_ACTION = 3,
			SCE_NP_MATCHING2_EVENT_CAUSE_SERVER_OPERATION = 4,
			SCE_NP_MATCHING2_EVENT_CAUSE_MEMBER_DISAPPEARED = 5,
			SCE_NP_MATCHING2_EVENT_CAUSE_SERVER_INTERNAL = 6,
			SCE_NP_MATCHING2_EVENT_CAUSE_CONNECTION_ERROR = 7,
			SCE_NP_MATCHING2_EVENT_CAUSE_NP_SIGNED_OUT = 8,
			SCE_NP_MATCHING2_EVENT_CAUSE_SYSTEM_ERROR = 9,
			SCE_NP_MATCHING2_EVENT_CAUSE_CONTEXT_ERROR = 10,
			SCE_NP_MATCHING2_EVENT_CAUSE_CONTEXT_ACTION = 11,
		}

		public struct SceNpMatching2CreateJoinRoomRequestA
		{
			public ushort maxSlot;
			public byte teamId;
			public byte padding1;
			public byte padding2;
			public byte padding3;
			public byte padding4;
			public byte padding5;
			public uint flagAttr;
			public uint worldId;
			public ulong lobbyId;
			public global::System.IntPtr roomPassword;
			public global::System.IntPtr passwordSlotMask;
			public global::System.IntPtr groupConfig;
			public ulong groupConfigNum;
			public global::System.IntPtr joinRoomGroupLabel;
			public global::System.IntPtr allowedUser;
			public ulong allowedUserNum;
			public global::System.IntPtr blockedUser;
			public ulong blockedUserNum;
			public global::System.IntPtr roomBinAttrInternal;
			public ulong roomBinAttrInternalNum;
			public global::System.IntPtr roomSearchableIntAttrExternal;
			public ulong roomSearchableIntAttrExternalNum;
			public global::System.IntPtr roomSearchableBinAttrExternal;
			public ulong roomSearchableBinAttrExternalNum;
			public global::System.IntPtr roomBinAttrExternal;
			public ulong roomBinAttrExternalNum;
			public global::System.IntPtr roomMemberBinAttrInternal;
			public ulong roomMemberBinAttrInternalNum;
			public global::System.IntPtr sigOptParam;
		}

		public struct SceNpMatching2RequestOptParam
		{
			public global::System.IntPtr cbFunc;
			public global::System.IntPtr cbFuncArg;
			public uint timeout;
			public ushort appReqId;
			public byte padding1;
			public byte padding2;
		}

		public struct SceNpMatching2GetWorldInfoListRequest
		{
			public ushort serverId;
		}

		public struct SceNpMatching2SignalingOptParam
		{
			public byte type;
			public byte flag;
			public ushort hubMemberId;
			public byte padding1;
			public byte padding2;
			public byte padding3;
			public byte padding4;
		}

		public enum SignalingType : int
		{
			SCE_NP_MATCHING2_SIGNALING_TYPE_NONE = 0,
			SCE_NP_MATCHING2_SIGNALING_TYPE_MESH = 1,
			SCE_NP_MATCHING2_SIGNALING_TYPE_STAR = 2,
		}

		public struct SceNpMatching2GetWorldInfoListResponse
		{
			public global::System.IntPtr world;
			public ulong worldNum;
		}

		public struct SceNpMatching2World
		{
			public global::System.IntPtr next;
			public uint worldId;
			public uint numOfLobby;
			public uint maxNumOfTotalLobbyMember;
			public uint curNumOfTotalLobbyMember;
			public uint curNumOfRoom;
			public uint curNumOfTotalRoomMember;
			public byte reserved1;
			public byte reserved2;
			public byte reserved3;
			public byte reserved4;
			public byte reserved5;
			public byte reserved6;
			public byte reserved7;
			public byte reserved8;
		}

		public struct SceNpMatching2RoomDataInternal
		{
			public ushort publicSlotNum;
			public ushort privateSlotNum;
			public ushort openPublicSlotNum;
			public ushort openPrivateSlotNum;
			public ushort maxSlot;
			public ushort serverId;
			public uint worldId;
			public ulong lobbyId;
			public ulong roomId;
			public ulong passwordSlotMask;
			public ulong joinedSlotMask;
			public global::System.IntPtr roomGroup;
			public ulong roomGroupNum;
			public uint flagAttr;
			public byte padding1;
			public byte padding2;
			public byte padding3;
			public byte padding4;
			public global::System.IntPtr roomBinAttrInternal;
			public ulong roomBinAttrInternalNum;
		}

		public struct SceNpMatching2SearchRoomRequest
		{
			public int option;
			public uint worldId;
			public ulong lobbyId;
			public uint rangeFilter_startIndex;
			public uint rangeFilter_max;
			public uint flagFilter;
			public uint flagAttr;
			public global::System.IntPtr intFilter;
			public ulong intFilterNum;
			public global::System.IntPtr binFilter;
			public ulong binFilterNum;
			public global::System.IntPtr attrId;
			public ulong attrIdNum;
		}

		public struct SceNpMatching2JoinRoomRequestA
		{
			public ulong roomId;
			public global::System.IntPtr roomPassword;
			public global::System.IntPtr joinRoomGroupLabel;
			public global::System.IntPtr roomMemberBinAttrInternal;
			public ulong roomMemberBinAttrInternalNum;
			public string optData_data;
			public ulong optData_len;
			public byte teamId;
			public byte padding1;
			public byte padding2;
			public byte padding3;
			public uint flagAttr;
			public global::System.IntPtr blockedUser;
			public ulong blockedUserNum;
			public string data;
		}

		public struct SignalingEventData
		{
			public ushort ctxId;
			public ulong roomId;
			public ushort peerMemberId;
			public ushort evnt;
			private int errorCode;
		}

		public struct ConnectionInfoA
		{
			public ushort port;
			public string strIp;
		}

		public struct SceNpMatching2LeaveRoomRequest
		{
			public ulong roomId;
			public string optData_data;
			public ulong optData_len;
		}

		public struct SceNpMatching2LeaveRoomResponse
		{
			public ulong roomId;
		}

		public struct RoomEvent_Data
		{
			public ushort ctxId;
			public ulong roomId;
			public ushort evnt;
		}

		public struct RoomEvent_UpdateInfo_Data
		{
			public ushort ctxId;
			public ulong roomId;
			public ushort evnt;
			public byte data_eventCause;
			public byte data_padding1;
			public byte data_padding2;
			public byte data_padding3;
			public int data_errorCode;
			public string data_optData_data;
			public ulong data_optData_len;
		}

		public struct RoomEvent_RoomMemberUpdateInfoA_Data
		{
			public ushort ctxId;
			public ulong roomId;
			public ushort evnt;
			public global::Wish.Core.SceNpOnlineId npOnlineId;
			public ulong npAccountId;
			public ushort peerMemberId;
			public byte natType;
			public byte eventCause;
		}

		public struct JoinedRoomData
		{
			public ulong roomId;
			public ushort ownerMemberId;
			public global::Wish.Core.SceNpOnlineId ownerNpOnlineId;
			public ulong ownerNpAccountId;
		}

		public struct RequestError
		{
			public ushort evnt;
			public int errorCode;
			public uint reqID;
		}

		public struct RequestSuccess
		{
			public ushort evnt;
			public uint reqID;
		}

		public enum Matching2ServerError : int
		{
			SCE_NP_MATCHING2_SERVER_ERROR_BAD_REQUEST = -2141909759,
			SCE_NP_MATCHING2_SERVER_ERROR_SERVICE_UNAVAILABLE = -2141909758,
			SCE_NP_MATCHING2_SERVER_ERROR_BUSY = -2141909757,
			SCE_NP_MATCHING2_SERVER_ERROR_END_OF_SERVICE = -2141909756,
			SCE_NP_MATCHING2_SERVER_ERROR_INTERNAL_SERVER_ERROR = -2141909755,
			SCE_NP_MATCHING2_SERVER_ERROR_PLAYER_BANNED = -2141909754,
			SCE_NP_MATCHING2_SERVER_ERROR_FORBIDDEN = -2141909753,
			SCE_NP_MATCHING2_SERVER_ERROR_BLOCKED = -2141909752,
			SCE_NP_MATCHING2_SERVER_ERROR_UNSUPPORTED_NP_ENV = -2141909751,
			SCE_NP_MATCHING2_SERVER_ERROR_INVALID_TICKET = -2141909750,
			SCE_NP_MATCHING2_SERVER_ERROR_INVALID_SIGNATURE = -2141909749,
			SCE_NP_MATCHING2_SERVER_ERROR_EXPIRED_TICKET = -2141909748,
			SCE_NP_MATCHING2_SERVER_ERROR_ENTITLEMENT_REQUIRED = -2141909747,
			SCE_NP_MATCHING2_SERVER_ERROR_NO_SUCH_CONTEXT = -2141909746,
			SCE_NP_MATCHING2_SERVER_ERROR_CLOSED = -2141909745,
			SCE_NP_MATCHING2_SERVER_ERROR_NO_SUCH_TITLE = -2141909744,
			SCE_NP_MATCHING2_SERVER_ERROR_NO_SUCH_WORLD = -2141909743,
			SCE_NP_MATCHING2_SERVER_ERROR_NO_SUCH_LOBBY = -2141909742,
			SCE_NP_MATCHING2_SERVER_ERROR_NO_SUCH_ROOM = -2141909741,
			SCE_NP_MATCHING2_SERVER_ERROR_NO_SUCH_LOBBY_INSTANCE = -2141909740,
			SCE_NP_MATCHING2_SERVER_ERROR_NO_SUCH_ROOM_INSTANCE = -2141909739,
			SCE_NP_MATCHING2_SERVER_ERROR_PASSWORD_MISMATCH = -2141909737,
			SCE_NP_MATCHING2_SERVER_ERROR_LOBBY_FULL = -2141909736,
			SCE_NP_MATCHING2_SERVER_ERROR_ROOM_FULL = -2141909735,
			SCE_NP_MATCHING2_SERVER_ERROR_GROUP_FULL = -2141909733,
			SCE_NP_MATCHING2_SERVER_ERROR_NO_SUCH_USER = -2141909732,
			SCE_NP_MATCHING2_SERVER_ERROR_GROUP_PASSWORD_MISMATCH = -2141909731,
			SCE_NP_MATCHING2_SERVER_ERROR_TITLE_PASSPHRASE_MISMATCH = -2141909730,
			SCE_NP_MATCHING2_SERVER_ERROR_LOBBY_ALREADY_EXIST = -2141909723,
			SCE_NP_MATCHING2_SERVER_ERROR_ROOM_ALREADY_EXIST = -2141909722,
			SCE_NP_MATCHING2_SERVER_ERROR_CONSOLE_BANNED = -2141909720,
			SCE_NP_MATCHING2_SERVER_ERROR_NO_ROOMGROUP = -2141909719,
			SCE_NP_MATCHING2_SERVER_ERROR_NO_SUCH_GROUP = -2141909718,
			SCE_NP_MATCHING2_SERVER_ERROR_NO_PASSWORD = -2141909717,
			SCE_NP_MATCHING2_SERVER_ERROR_INVALID_GROUP_SLOT_NUM = -2141909716,
			SCE_NP_MATCHING2_SERVER_ERROR_INVALID_PASSWORD_SLOT_MASK = -2141909715,
			SCE_NP_MATCHING2_SERVER_ERROR_DUPLICATE_GROUP_LABEL = -2141909714,
			SCE_NP_MATCHING2_SERVER_ERROR_REQUEST_OVERFLOW = -2141909713,
			SCE_NP_MATCHING2_SERVER_ERROR_ALREADY_JOINED = -2141909712,
			SCE_NP_MATCHING2_SERVER_ERROR_NAT_TYPE_MISMATCH = -2141909711,
			SCE_NP_MATCHING2_SERVER_ERROR_ROOM_INCONSISTENCY = -2141909710,
			SCE_NP_MATCHING2_SERVER_ERROR_BLOCKED_USER_IN_ROOM = -2141909709,
		}

		public struct SceNpMatching2GetRoomMemberDataInternalRequest
		{
			public ulong roomId;
			public ushort memberId;
			public char padding0;
			public char padding1;
			public char padding2;
			public char padding3;
			public char padding4;
			public char padding5;
			public global::System.IntPtr attrId;
			public ulong attrIdNum;
		}

		public struct GetRoomMemberDataInternalResult
		{
			public ulong npAccountId;
			public global::Wish.Core.SceNpOnlineId npOnlineId;
			public ushort memberId;
		}

		public struct SceNpMatching2IntAttr
		{
			public ushort id;
			public byte padding0;
			public byte padding1;
			public uint num;
		}

		public enum SceNpMatching2RoomSearchableIntAttrExternalID : int
		{
			NUM = 8,
			ID_1 = 76,
			ID_2 = 77,
			ID_3 = 78,
			ID_4 = 79,
			ID_5 = 80,
			ID_6 = 81,
			ID_7 = 82,
			ID_8 = 83,
		}

		public enum SceNpMatching2Operator : int
		{
			SCE_NP_MATCHING2_OPERATOR_EQ = 1,
			SCE_NP_MATCHING2_OPERATOR_NE = 2,
			SCE_NP_MATCHING2_OPERATOR_LT = 3,
			SCE_NP_MATCHING2_OPERATOR_LE = 4,
			SCE_NP_MATCHING2_OPERATOR_GT = 5,
			SCE_NP_MATCHING2_OPERATOR_GE = 6,
		}

		public struct SceNpMatching2IntSearchFilter
		{
			public byte searchOperator;
			public byte padding0;
			public byte padding1;
			public byte padding2;
			public byte padding3;
			public byte padding4;
			public byte padding5;
			public byte padding6;
			public global::Wish.Core.PS4Matching2.SceNpMatching2IntAttr attr;
		}

		public struct SceNpMatching2SetRoomDataExternalRequest
		{
			public ulong roomId;
			public global::System.IntPtr roomSearchableIntAttrExternal;
			public ulong roomSearchableIntAttrExternalNum;
			public global::System.IntPtr roomSearchableBinAttrExternal;
			public ulong roomSearchableBinAttrExternalNum;
			public global::System.IntPtr roomBinAttrExternal;
			public ulong roomBinAttrExternalNum;
		}

		public struct SceNpMatching2SetRoomDataInternalRequest
		{
			public ulong roomId;
			public uint flagFilter;
			public uint flagAttr;
			public global::System.IntPtr roomBinAttrInternal;
			public ulong roomBinAttrInternalNum;
			public global::System.IntPtr passwordConfig;
			public ulong passwordConfigNum;
			public global::System.IntPtr passwordSlotMask;
			public global::System.IntPtr ownerPrivilegeRank;
			public ulong ownerPrivilegeRankNum;
		}
	}
}
