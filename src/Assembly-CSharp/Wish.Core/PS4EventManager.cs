// PS4 native layer replaced by a managed no-op stand-in (desktop port).
namespace Wish.Core
{
	public class PS4EventManager : global::UnityEngine.MonoBehaviour
	{
		private static global::Wish.Core.SceNpPlayTogetherInvitee[] m_playTogetherIDs;
		private static global::System.IntPtr m_playTogetherHostEventParam;
		private static global::System.IntPtr m_sessionInvitationEventParam;
		public PS4EventManager() { }
		private void Awake() { }
		private void OnDestroy() { }
		public static void UpdateEvents() { }
		public static event global::Wish.Core.PS4EventManager.OnPlayTogetherDelegate OnPlayTogether;

		public delegate void OnPlayTogetherDelegate(global::Wish.Core.SceNpPlayTogetherInvitee[] ids, int numIDs);
	}
}
