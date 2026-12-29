namespace HutongGames.PlayMaker.Actions
{
	public class GetFinalePointsComment : global::HutongGames.PlayMaker.FsmStateAction
	{
		public global::HutongGames.PlayMaker.FsmEvent Points;
		public global::HutongGames.PlayMaker.FsmEvent CrucialPoints;
		public global::HutongGames.PlayMaker.FsmEvent NoAnswer;
		public GetFinalePointsComment() { }
		public override void OnEnter()
		{
			int num = global::KnowledgeIsPower.CommentaryApi.NumberOfPlayersInEndZone();
			int num2 = global::KnowledgeIsPower.CommentaryApi.AmountOfPlayersAnswered();
			global::HutongGames.PlayMaker.FsmEvent fsmEvent;
			if (num2 == 0)
			{
				fsmEvent = NoAnswer;
			}
			else if (num == 0)
			{
				fsmEvent = Points;
			}
			else
			{
				fsmEvent = CrucialPoints;
			}
			base.Fsm.Event(fsmEvent);
			Finish();
		}
	}
}
