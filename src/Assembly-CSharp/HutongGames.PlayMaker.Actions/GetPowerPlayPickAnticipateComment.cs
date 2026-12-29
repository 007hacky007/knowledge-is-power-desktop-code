namespace HutongGames.PlayMaker.Actions
{
	public class GetPowerPlayPickAnticipateComment : global::HutongGames.PlayMaker.FsmStateAction
	{
		public global::HutongGames.PlayMaker.FsmEvent PickAnticipate;
		public global::HutongGames.PlayMaker.FsmEvent PickAnticipateRandom;
		public GetPowerPlayPickAnticipateComment() { }
		public override void OnEnter()
		{
			global::HutongGames.PlayMaker.FsmEvent fsmEvent;
			if (global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.RoundManager>.Instance.CurrentIterationOfGame < 3)
			{
				fsmEvent = PickAnticipate;
			}
			else
			{
				fsmEvent = PickAnticipateRandom;
			}
			base.Fsm.Event(fsmEvent);
			Finish();
		}
	}
}
