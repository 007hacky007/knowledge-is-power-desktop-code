// PS4 native layer replaced by a managed no-op stand-in (desktop port).
namespace Wish.Core
{
	public class PS4InvitationManager : global::Wish.Core.Singleton<global::Wish.Core.PS4InvitationManager>, global::Wish.Core.IPS4InvitationManager
	{
		public global::Wish.Core.PS4InvitationManager.PS4_InvitationEventParam m_InvitationParam;
		private const int SCE_NP_SESSION_ID_MAX_SIZE = 45;
		private const int SCE_NP_INVITATION_ID_MAX_SIZE = 60;
		public PS4InvitationManager() { }
		private void Awake() { base.Awake(this); }
		private void Start() { }
		public void HandleInvitationEventParam(byte[] param) { }
		public void ProcessSceNpSessionInvitationEventParam(global::System.IntPtr param) { }
		public void JoinSession() { }
		public global::Wish.Core.IPS4Session _ps4Session { private get; set; }
		public event global::Wish.Core.PS4InvitationManager.OnInvitationDataReceivedDelegate OnInvitationDataReceived;

		public delegate void OnInvitationDataReceivedDelegate();

		public struct PS4_InvitationEventParam
		{
			public string m_SessionId;
			public string m_InvitationId;
			public int m_EventFlag;
			public string m_OnlineId;
			public int m_UserId;
		}

		public struct SceNpSessionInvitationEventParam
		{
			public string sessionId_data;
			public byte sessionId_term;
			public byte sessionId_padding1;
			public byte sessionId_padding2;
			public string invitationId_data;
			public byte invitationId_term;
			public byte invitationId_padding1;
			public byte invitationId_padding2;
			public byte invitationId_padding3;
			public int flag;
			public string padding;
			public string onlineId_data;
			public byte onlineId_padding1;
			public byte onlineId_padding2;
			public byte onlineId_padding3;
			public int userId;
			public string referralOnlineId_data;
			public byte referralOnlineId_padding1;
			public byte referralOnlineId_padding2;
			public byte referralOnlineId_padding3;
			public ulong referralAccountId;
		}
	}
}
