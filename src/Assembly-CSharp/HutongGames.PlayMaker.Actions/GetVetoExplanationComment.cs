namespace HutongGames.PlayMaker.Actions
{
	public class GetVetoExplanationComment : global::HutongGames.PlayMaker.FsmStateAction
	{
		public global::HutongGames.PlayMaker.FsmEvent VetoExplanation;
		public GetVetoExplanationComment() { }
		public override void OnEnter()
		{
			if (global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.RoundManager>.Instance.CurrentIterationOfGame == 1)
			{
				base.Fsm.Event(VetoExplanation);
			}
			Finish();
		}
	}
}
