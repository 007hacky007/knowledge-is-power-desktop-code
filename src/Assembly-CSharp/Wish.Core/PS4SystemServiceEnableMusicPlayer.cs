// PS4 native layer replaced by a managed no-op stand-in (desktop port).
namespace Wish.Core
{
	public class PS4SystemServiceEnableMusicPlayer : global::UnityEngine.MonoBehaviour
	{
		public PS4SystemServiceEnableMusicPlayer() { }
		private static void SystemServiceEnableMusicPlayer(bool enable) { }
		private void Awake() { }
		private void OnApplicationQuit() { }
		private void OnDestroy() { }
	}
}
