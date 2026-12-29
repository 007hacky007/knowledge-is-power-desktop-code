namespace KnowledgeIsPower
{
	public class MultiMeshPowerPlayResolution : global::KnowledgeIsPower.PowerPlayResolution
	{
		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::UnityEngine.GameObject> m_SubMesh;
		[global::UnityEngine.SerializeField]
		private global::PlayMakerFSM m_FSM;
		private static global::HutongGames.PlayMaker.FsmEventTarget s_EventTarget = new global::HutongGames.PlayMaker.FsmEventTarget();
		public MultiMeshPowerPlayResolution()
		{
			m_SubMesh = new global::System.Collections.Generic.List<global::UnityEngine.GameObject>();
		}

		public void ToggleSubMesh(int subMeshIndex, bool state)
		{
			if (subMeshIndex >= 0 && subMeshIndex < m_SubMesh.Count)
			{
				m_SubMesh[subMeshIndex].SetActive(state);
			}
			int num = subMeshIndex + 1;
			for (int i = num; i < m_SubMesh.Count; i++)
			{
				m_SubMesh[i].SetActive(false);
			}
			if (state && m_FSM != null && subMeshIndex != 0)
			{
				s_EventTarget.target = global::HutongGames.PlayMaker.FsmEventTarget.EventTarget.Self;
				m_FSM.Fsm.Event(s_EventTarget, num.ToString());
			}
		}

		public override void TurnOffPowerPlayResolution()
		{
			for (int i = 0; i < m_SubMesh.Count; i++)
			{
				m_SubMesh[i].SetActive(false);
			}
			base.TurnOffPowerPlayResolution();
		}
	}
}
