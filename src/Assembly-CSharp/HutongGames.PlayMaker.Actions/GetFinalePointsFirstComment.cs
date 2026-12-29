namespace HutongGames.PlayMaker.Actions
{
	public class GetFinalePointsFirstComment : global::HutongGames.PlayMaker.FsmStateAction
	{
		public global::HutongGames.PlayMaker.FsmEvent PointsFirst;
		public GetFinalePointsFirstComment() { }
		public override void OnEnter()
		{
			if (global::KnowledgeIsPower.CommentaryApi.FinaleQuestionNumber() == 1)
			{
				base.Fsm.Event(PointsFirst);
			}
			Finish();
		}
	}
}
