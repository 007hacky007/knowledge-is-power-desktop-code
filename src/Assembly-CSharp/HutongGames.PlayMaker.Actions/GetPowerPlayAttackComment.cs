namespace HutongGames.PlayMaker.Actions
{
	public class GetPowerPlayAttackComment : global::HutongGames.PlayMaker.FsmStateAction
	{
		public global::HutongGames.PlayMaker.FsmEvent EarlyQuestion;
		public global::HutongGames.PlayMaker.FsmEvent LaterQuestion;
		public GetPowerPlayAttackComment() {  }
		public override void OnEnter()
		{
			global::HutongGames.PlayMaker.FsmEvent fsmEvent;
			if (global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.RoundManager>.Instance.CurrentIterationOfGame < 3)
			{
				fsmEvent = EarlyQuestion;
			}
			else
			{
				fsmEvent = LaterQuestion;
			}
			base.Fsm.Event(fsmEvent);
			Finish();
		}
	}
}
