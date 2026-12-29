// Instance wrapper over the managed PS4 stand-in (desktop port).
namespace Wish.Core
{
	public class PS4NpFriendListDialogImpl : object, global::Wish.Core.IPS4NpFriendListDialogImpl
	{
		public PS4NpFriendListDialogImpl() { }
		public int LoadModule() { return PS4NpFriendListDialog.LoadModule(); }
		public int UnloadModule() { return PS4NpFriendListDialog.UnloadModule(); }
		public int Initialize() { return PS4NpFriendListDialog.Initialize(); }
		public int Terminate() { return PS4NpFriendListDialog.Terminate(); }
		public int Open(int mode, string title, int menuItems, int selectMultipleOptions, int max) { return PS4NpFriendListDialog.Open(mode, title, menuItems, selectMultipleOptions, max); }
		public int Open_WithPlayerStatuses(int mode, string title, int menuItems, int selectMultipleOptions, int max, global::System.IntPtr playerList, int playerListNum) { return PS4NpFriendListDialog.Open_WithPlayerStatuses(mode, title, menuItems, selectMultipleOptions, max, playerList, playerListNum); }
		public int GetStatus() { return PS4NpFriendListDialog.GetStatus(); }
		public int UpdateStatus() { return PS4NpFriendListDialog.UpdateStatus(); }
		public int Close() { return PS4NpFriendListDialog.Close(); }
		public bool SelectedPlayers_GetAreAny() { return PS4NpFriendListDialog.SelectedPlayers_GetAreAny(); }
		public bool SelectedPlayers_Get(global::System.IntPtr outItem) { return PS4NpFriendListDialog.SelectedPlayers_Get(outItem); }
		public bool SelectedPlayers_GetLostFlag() { return PS4NpFriendListDialog.SelectedPlayers_GetLostFlag(); }
		public void SelectedPlayers_ClearLostFlag() { PS4NpFriendListDialog.SelectedPlayers_ClearLostFlag(); }
		public int SelectedPlayers_GetAll(global::System.IntPtr outItems) { return PS4NpFriendListDialog.SelectedPlayers_GetAll(outItems); }
		public int Open(int mode, string title, int menuItems, int selectMultipleOptions, int max, global::System.Collections.Generic.List<ulong> alreadyJoinedAccountIDs) { return PS4NpFriendListDialog.Open(mode, title, menuItems, selectMultipleOptions, max, alreadyJoinedAccountIDs); }
		public int GetResult(ref global::Wish.Core.PS4NpFriendListDialog.SceNpFriendListDialogResultA result) { return PS4NpFriendListDialog.GetResult(ref result); }
	}
}
