namespace KnowledgeIsPower
{
	public class ReleaseNextCharacter : global::UnityEngine.MonoBehaviour
	{
		private global::System.Collections.Generic.List<global::UnityEngine.GameObject> actioned;
		private global::PlayMakerFSM[] m_NavFSMs;
		private bool initialised;
		public ReleaseNextCharacter() { }
		public void Initialise()
		{
			actioned = new global::System.Collections.Generic.List<global::UnityEngine.GameObject>();
			m_NavFSMs = new global::PlayMakerFSM[6];
			initialised = true;
		}

		public void AddFSM(int index, global::PlayMakerFSM fsm)
		{
			m_NavFSMs[index] = fsm;
		}

		private void OnTriggerEnter(global::UnityEngine.Collider c)
		{
			if (!initialised)
			{
				return;
			}
			global::UnityEngine.GameObject gameObject = c.gameObject;
			if (actioned.Contains(gameObject))
			{
				return;
			}
			actioned.Add(gameObject);
			global::PlayMakerFSM componentInParent = gameObject.GetComponentInParent<global::PlayMakerFSM>();
			if (componentInParent != null)
			{
				for (int i = 0; i < m_NavFSMs.Length; i++)
				{
					if (m_NavFSMs[i] == componentInParent)
					{
						if (i + 1 < m_NavFSMs.Length && m_NavFSMs[i + 1] != null)
						{
							m_NavFSMs[i + 1].Fsm.Variables.GetFsmBool("Hold").Value = false;
						}
						break;
					}
				}
			}
		}
	}
}
