namespace HutongGames.PlayMaker.Actions
{
	public class GetFinaleQuestionComment : global::HutongGames.PlayMaker.FsmStateAction
	{
		public global::HutongGames.PlayMaker.FsmEvent QuestionFirst;
		public global::HutongGames.PlayMaker.FsmEvent Question;
		public global::HutongGames.PlayMaker.FsmEvent CrucialQuestion;
		public GetFinaleQuestionComment() {  }
		public override void OnEnter()
		{
			int num = global::KnowledgeIsPower.CommentaryApi.FinaleQuestionNumber();
			int num2 = global::KnowledgeIsPower.CommentaryApi.NumberOfPlayersInEndZone();
			if (num == 1)
			{
				base.Fsm.Event(QuestionFirst);
			}
			global::HutongGames.PlayMaker.FsmEvent fsmEvent;
			if (num2 == 0)
			{
				fsmEvent = Question;
			}
			else
			{
				fsmEvent = CrucialQuestion;
			}
			base.Fsm.Event(fsmEvent);
			Finish();
		}
	}
}
