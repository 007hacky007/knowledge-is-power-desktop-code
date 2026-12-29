namespace HutongGames.PlayMaker.Actions
{
	public class GetPowerPlayPickComment : global::HutongGames.PlayMaker.FsmStateAction
	{
		public global::HutongGames.PlayMaker.FsmEvent Tutorial;
		public global::HutongGames.PlayMaker.FsmEvent Pick;
		public global::HutongGames.PlayMaker.FsmEvent Penultimate;
		public global::HutongGames.PlayMaker.FsmEvent Last;
		public global::HutongGames.PlayMaker.FsmEvent PickRandom;
		public GetPowerPlayPickComment() {  }
		public override void OnEnter()
		{
			global::HutongGames.PlayMaker.FsmEvent fsmEvent;
			switch (global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.RoundManager>.Instance.CurrentIterationOfGame)
			{
			case 1:
				fsmEvent = Tutorial;
				break;
			case 2:
				fsmEvent = Pick;
				break;
			case 9:
				fsmEvent = Penultimate;
				break;
			case 10:
				fsmEvent = Last;
				break;
			default:
				fsmEvent = PickRandom;
				break;
			}
			base.Fsm.Event(fsmEvent);
			Finish();
		}
	}
}
