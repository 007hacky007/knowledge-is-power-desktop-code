namespace KnowledgeIsPower
{
	public class AnimationStateChange : global::UnityEngine.StateMachineBehaviour
	{
		private global::System.Action<global::UnityEngine.Animator, global::UnityEngine.AnimatorStateInfo, int> m_stateEntered = delegate
		{
		};
		private global::System.Action<global::UnityEngine.Animator, global::UnityEngine.AnimatorStateInfo, int> m_stateExited = delegate
		{
		};
		public AnimationStateChange() { }
		public override void OnStateEnter(global::UnityEngine.Animator animator, global::UnityEngine.AnimatorStateInfo stateInfo, int layerIndex)
		{
			m_stateEntered(animator, stateInfo, layerIndex);
		}
		public override void OnStateExit(global::UnityEngine.Animator animator, global::UnityEngine.AnimatorStateInfo stateInfo, int layerIndex)
		{
			m_stateExited(animator, stateInfo, layerIndex);
		}
		public event global::System.Action<global::UnityEngine.Animator, global::UnityEngine.AnimatorStateInfo, int> StateEntered
		{
			add
			{
				m_stateEntered = (global::System.Action<global::UnityEngine.Animator, global::UnityEngine.AnimatorStateInfo, int>)global::System.Delegate.Combine(m_stateEntered, value);
			}
			remove
			{
				m_stateEntered = (global::System.Action<global::UnityEngine.Animator, global::UnityEngine.AnimatorStateInfo, int>)global::System.Delegate.Remove(m_stateEntered, value);
			}
		}
		public event global::System.Action<global::UnityEngine.Animator, global::UnityEngine.AnimatorStateInfo, int> StateExited
		{
			add
			{
				m_stateExited = (global::System.Action<global::UnityEngine.Animator, global::UnityEngine.AnimatorStateInfo, int>)global::System.Delegate.Combine(m_stateExited, value);
			}
			remove
			{
				m_stateExited = (global::System.Action<global::UnityEngine.Animator, global::UnityEngine.AnimatorStateInfo, int>)global::System.Delegate.Remove(m_stateExited, value);
			}
		}
	}
}
