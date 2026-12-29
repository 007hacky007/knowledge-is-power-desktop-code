namespace KnowledgeIsPower
{
	public class BetPowerPlayResolution : global::KnowledgeIsPower.PowerPlayResolution
	{
		[global::UnityEngine.SerializeField]
		private global::PhysicalWalk.DampedSpringMotionCopier m_Balloon;
		[global::UnityEngine.SerializeField]
		private global::MegaWire m_Wire;
		private readonly global::UnityEngine.Vector3 m_Gravity = new global::UnityEngine.Vector3(0f, -9.81f, 0f);
		public BetPowerPlayResolution() { }
		public global::System.Collections.IEnumerator ToggleWire(bool enableWire)
		{
			yield return null;
		}
	}
}
