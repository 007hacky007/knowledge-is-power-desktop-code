namespace HutongGames.PlayMaker.Actions
{
	public class GetPowerPlayBetComment : global::HutongGames.PlayMaker.FsmStateAction
	{
		public global::HutongGames.PlayMaker.FsmEvent Bet;
		public global::HutongGames.PlayMaker.FsmEvent BetSecond;
		public global::HutongGames.PlayMaker.FsmEvent BetMulti;
		public GetPowerPlayBetComment() {  }
		public override void OnEnter()
		{
			global::HutongGames.PlayMaker.FsmEvent fsmEvent = null;
			int num = global::KnowledgeIsPower.PowerPlayRevealFlow.CurrentBetIteration;
			if (num == 3)
			{
				fsmEvent = BetMulti;
			}
			else if (num == 2)
			{
				fsmEvent = BetSecond;
			}
			else if (num == 1)
			{
				fsmEvent = Bet;
			}
			base.Fsm.Event(fsmEvent);
			Finish();
		}
	}
}
