namespace KnowledgeIsPower
{
	public class ActiveIdleStateChange : global::KnowledgeIsPower.AnimationStateChange
	{
		private global::System.Action<global::UnityEngine.Animator, int> m_stateMachineExited = delegate
		{
		};
		public ActiveIdleStateChange() { }
		public override void OnStateMachineExit(global::UnityEngine.Animator animator, int stateMachinePathHash)
		{
			m_stateMachineExited(animator, stateMachinePathHash);
		}

		public event global::System.Action<global::UnityEngine.Animator, int> StateMachineExited
		{
			add
			{
				m_stateMachineExited = (global::System.Action<global::UnityEngine.Animator, int>)global::System.Delegate.Combine(m_stateMachineExited, value);
			}
			remove
			{
				m_stateMachineExited = (global::System.Action<global::UnityEngine.Animator, int>)global::System.Delegate.Remove(m_stateMachineExited, value);
			}
		}
	}
}
