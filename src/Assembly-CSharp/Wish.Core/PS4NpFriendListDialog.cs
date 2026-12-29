// PS4 native layer replaced by a managed no-op stand-in (desktop port).
namespace Wish.Core
{
	public class PS4NpFriendListDialog : object
	{
		private static readonly PortCommonDialogState s_state = new PortCommonDialogState("PS4NpFriendListDialog");
		public const int SCE_NP_FRIEND_LIST_DIALOG_SELECT_MAX = 256;
		public PS4NpFriendListDialog() { }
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
		public static int Open(int mode, string title, int menuItems, int selectMultipleOptions, int max)
		{
			return s_state.Open("friend list: " + title);
		}
		public static int Open_WithPlayerStatuses(int mode, string title, int menuItems, int selectMultipleOptions, int max, global::System.IntPtr playerList, int playerListNum)
		{
			return s_state.Open("friend list: " + title);
		}
		public static int GetStatus()
		{
			return s_state.Status;
		}
		public static int UpdateStatus()
		{
			return s_state.Update();
		}
		public static int Close()
		{
			return s_state.Close();
		}
		private static int GetResult(global::System.IntPtr pResult)
		{
			return s_state.IsFinished ? 0 : PortCommonDialogState.ErrorInvalidState;
		}
		public static bool SelectedPlayers_GetAreAny() { return default; }
		public static bool SelectedPlayers_Get(global::System.IntPtr outItem) { return default; }
		public static bool SelectedPlayers_GetLostFlag() { return default; }
		public static void SelectedPlayers_ClearLostFlag() { }
		public static int SelectedPlayers_GetAll(global::System.IntPtr outItems) { return default; }
		public static int GetResult(ref global::Wish.Core.PS4NpFriendListDialog.SceNpFriendListDialogResultA result)
		{
			result = default(SceNpFriendListDialogResultA); if (!s_state.IsFinished) { return PortCommonDialogState.ErrorInvalidState; } result.result = 1; return 0;
		}
		public static int Open(int mode, string title, int menuItems, int selectMultipleOptions, int max, global::System.Collections.Generic.List<ulong> alreadyJoinedAccountIDs)
		{
			return s_state.Open("friend list: " + title);
		}
		public struct SceNpFriendListDialogResultA
		{
			public int result;
			public int userAction;
			public global::Wish.Core.SceNpOnlineId onlineId;
			public ulong accountId;
			public int padding;
			public global::System.IntPtr userData;
			public string reserved;
		}

		public enum Mode : int
		{
			SCE_NP_FRIEND_LIST_DIALOG_MODE_INVALID = 0,
			SCE_NP_FRIEND_LIST_DIALOG_MODE_FRIEND_LIST = 1,
			SCE_NP_FRIEND_LIST_DIALOG_MODE_SELECT_MULTIPLE = 2,
		}

		[global::System.FlagsAttribute]
		public enum MenuItems : int
		{
			SCE_NP_FRIEND_LIST_DIALOG_MENU_ITEM_INVALID = 0,
			SCE_NP_FRIEND_LIST_DIALOG_MENU_ITEM_SEARCH = 1,
			SCE_NP_FRIEND_LIST_DIALOG_MENU_ITEM_ALL_FRIENDS = 4,
			SCE_NP_FRIEND_LIST_DIALOG_MENU_ITEM_PLAYERS_MET = 8,
			SCE_NP_FRIEND_LIST_DIALOG_MENU_ITEM_PARTY_MEMBER = 16,
			SCE_NP_FRIEND_LIST_DIALOG_MENU_ITEM_FAVORITE_GROUPS = 32,
			SCE_NP_FRIEND_LIST_DIALOG_MENU_ITEM_ONLINE = 2,
		}

		[global::System.FlagsAttribute]
		public enum MultipleOptions : int
		{
			SCE_NP_FRIEND_LIST_DIALOG_SELECT_OPTION_NONE = 0,
			SCE_NP_FRIEND_LIST_DIALOG_SELECT_OPTION_ENABLE_BLOCK_PLAYER = 1,
			SCE_NP_FRIEND_LIST_DIALOG_SELECT_OPTION_ENABLE_NO_ONE_SELECTED = 2,
		}

		public enum SceNpFriendListDialogPlayerStatus : int
		{
			SCE_NP_FRIEND_LIST_PLAYER_STATUS_SELECTED = 0,
			SCE_NP_FRIEND_LIST_PLAYER_STATUS_DISABLE = 1,
			SCE_NP_FRIEND_LIST_PLAYER_STATUS_DISABLE_CANT_SELECT = 2,
			SCE_NP_FRIEND_LIST_PLAYER_STATUS_DISABLE_JOINED = 3,
			SCE_NP_FRIEND_LIST_PLAYER_STATUS_DISABLE_BLOCKED = 4,
		}

		public struct SceNpFriendListDialogPlayerParamA
		{
			public ulong accountId;
			public int status;
			public byte reserved0;
			public byte reserved1;
			public byte reserved2;
			public byte reserved3;
			public byte reserved4;
			public byte reserved5;
			public byte reserved6;
			public byte reserved7;
		}

		public struct SceNpFriendListDialogUserInfo
		{
			public global::Wish.Core.SceNpOnlineId onlineId;
			public ulong accountId;
		}
	}
}
