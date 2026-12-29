namespace HutongGames.PlayMaker.Actions
{
	public class ShortIntro : global::HutongGames.PlayMaker.FsmStateAction
	{
		public global::HutongGames.PlayMaker.FsmEvent m_YesEvent;
		public global::HutongGames.PlayMaker.FsmEvent m_NoEvent;
		public ShortIntro() { }
		public override void OnEnter()
		{
			global::HutongGames.PlayMaker.FsmEvent fsmEvent;
			if (global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.GameManager>.Instance.ShortIntro)
			{
				fsmEvent = m_YesEvent;
			}
			else
			{
				fsmEvent = m_NoEvent;
			}
			base.Fsm.Event(fsmEvent);
		}
	}
}
