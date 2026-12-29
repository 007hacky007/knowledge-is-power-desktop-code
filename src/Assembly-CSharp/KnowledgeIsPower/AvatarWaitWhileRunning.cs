namespace KnowledgeIsPower
{
	public class AvatarWaitWhileRunning : global::HutongGames.PlayMaker.FsmStateAction
	{
		private global::KnowledgeIsPower.AvatarManager m_manager;
		public AvatarWaitWhileRunning() { }
		public override void OnEnter()
		{
			m_manager = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.AvatarManager>.Instance;
		}

		public override void OnUpdate()
		{
			if (!m_manager.AnyAvatarsRunning())
			{
				Finish();
			}
		}
	}
}
