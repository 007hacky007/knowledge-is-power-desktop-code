namespace HutongGames.PlayMaker.Actions
{
	public class GetAnswerResultIntroComment : global::HutongGames.PlayMaker.FsmStateAction
	{
		public global::HutongGames.PlayMaker.FsmEvent AllWrong;
		public global::HutongGames.PlayMaker.FsmEvent NoOneAnswered;
		public GetAnswerResultIntroComment() { }
		public override void OnEnter()
		{
			global::KnowledgeIsPower.CommentaryApi.AmountOfPlayersInGame();
			int num = global::KnowledgeIsPower.CommentaryApi.AmountOfPlayersOnCorrectAnswer();
			global::KnowledgeIsPower.CommentaryApi.AmountOfPlayersOnLeastPopularAnswer();
			int num2 = global::KnowledgeIsPower.CommentaryApi.AmountOfPlayersAnswered();
			global::HutongGames.PlayMaker.FsmEvent fsmEvent;
			if (num2 == 0)
			{
				fsmEvent = NoOneAnswered;
			}
			else
			{
				if (num != 0)
				{
					return;
				}
				fsmEvent = AllWrong;
			}
			base.Fsm.Event(fsmEvent);
			Finish();
		}
		private void FireEventAndFinish(global::HutongGames.PlayMaker.FsmEvent fsmEvent)
		{
			base.Fsm.Event(fsmEvent);
			Finish();
		}
	}
}
