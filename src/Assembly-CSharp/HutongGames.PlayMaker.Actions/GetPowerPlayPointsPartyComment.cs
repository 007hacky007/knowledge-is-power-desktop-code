namespace HutongGames.PlayMaker.Actions
{
	public class GetPowerPlayPointsPartyComment : global::HutongGames.PlayMaker.FsmStateAction
	{
		public global::HutongGames.PlayMaker.FsmEvent PointsParty;
		public global::HutongGames.PlayMaker.FsmEvent PointsPartySecond;
		public global::HutongGames.PlayMaker.FsmEvent PointsPartyMulti;
		public GetPowerPlayPointsPartyComment() {  }
		public override void OnEnter()
		{
			global::HutongGames.PlayMaker.FsmEvent fsmEvent = null;
			int num = global::KnowledgeIsPower.PowerPlayRevealFlow.CurrentFlashPointsIteration;
			if (num == 3)
			{
				fsmEvent = PointsPartyMulti;
			}
			else if (num == 2)
			{
				fsmEvent = PointsPartySecond;
			}
			else if (num == 1)
			{
				fsmEvent = PointsParty;
			}
			base.Fsm.Event(fsmEvent);
			Finish();
		}
	}
}
