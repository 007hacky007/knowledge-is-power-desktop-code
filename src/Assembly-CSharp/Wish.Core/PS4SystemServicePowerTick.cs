// PS4 native layer replaced by a managed no-op stand-in (desktop port).
namespace Wish.Core
{
	public class PS4SystemServicePowerTick : global::UnityEngine.MonoBehaviour
	{
		private bool firePowerTickRoutine;
		public PS4SystemServicePowerTick() { }
		private static uint SystemServicePowerTick() { return default; }
		private global::System.Collections.IEnumerator SystemServicePowerTickRoutine() { yield break; }
		private void Update() { }
	}
}
