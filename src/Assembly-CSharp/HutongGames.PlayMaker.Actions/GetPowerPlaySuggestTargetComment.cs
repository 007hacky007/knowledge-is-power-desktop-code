namespace HutongGames.PlayMaker.Actions
{
	public class GetPowerPlaySuggestTargetComment : global::HutongGames.PlayMaker.FsmStateAction
	{
		public global::HutongGames.PlayMaker.FsmEvent SuggestTargetLead;
		public GetPowerPlaySuggestTargetComment() { }
		public override void OnEnter()
		{
			base.Fsm.Event(SuggestTargetLead);
			Finish();
		}
	}
}
