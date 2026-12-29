namespace HutongGames.PlayMaker.Actions
{
	public class GetPowerPlaySafeComment : global::HutongGames.PlayMaker.FsmStateAction
	{
		public global::HutongGames.PlayMaker.FsmEvent PowerPlaySafe;
		public global::HutongGames.PlayMaker.FsmEvent Random;
		public GetPowerPlaySafeComment() { }
		public override void OnEnter()
		{
			global::HutongGames.PlayMaker.FsmEvent fsmEvent;
			if (global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.RoundManager>.Instance.CurrentIterationOfGame < 3)
			{
				fsmEvent = PowerPlaySafe;
			}
			else
			{
				fsmEvent = Random;
			}
			base.Fsm.Event(fsmEvent);
			Finish();
		}
	}
}
