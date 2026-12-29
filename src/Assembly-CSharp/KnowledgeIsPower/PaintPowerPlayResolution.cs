namespace KnowledgeIsPower
{
	public class PaintPowerPlayResolution : global::KnowledgeIsPower.PowerPlayResolution
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.MeshRenderer m_Renderer;
		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::UnityEngine.ParticleSystemRenderer> m_Particles;
		public PaintPowerPlayResolution() { }
		public override void TurnOnPowerPlayResolution(global::UnityEngine.Transform trackObject, bool trackPosition, bool trackRotation)
		{
			base.TurnOnPowerPlayResolution(trackObject, trackPosition, trackRotation);
		}

		public override void TurnOffPowerPlayResolution()
		{
			base.TurnOffPowerPlayResolution(); // KIP-VERIFY: original wrote base private fields (m_TrackObject/m_TrackPosition/m_TrackRotation) and SetActive(false) inline; identical to the base TurnOffPowerPlayResolution body
		}

		public void SetColour(global::UnityEngine.Color colour)
		{
			for (int i = 0; i < m_Particles.Count; i++)
			{
				global::UnityEngine.ParticleSystemRenderer particleSystemRenderer = m_Particles[i];
				particleSystemRenderer.sharedMaterial.SetColor("_Color", colour);
				particleSystemRenderer.sharedMaterial.SetColor("_EmissionColor", colour);
			}
		}
	}
}
