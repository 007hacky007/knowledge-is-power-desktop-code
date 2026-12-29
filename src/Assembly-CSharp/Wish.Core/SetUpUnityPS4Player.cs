// PS4 native layer replaced by a managed no-op stand-in (desktop port).
namespace Wish.Core
{
	public class SetUpUnityPS4Player : global::UnityEngine.MonoBehaviour
	{
		public SetUpUnityPS4Player() { }
		private void Awake() { }
	}
}
