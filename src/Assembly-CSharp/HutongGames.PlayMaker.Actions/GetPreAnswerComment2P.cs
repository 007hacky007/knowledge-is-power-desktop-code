namespace HutongGames.PlayMaker.Actions
{
	public class GetPreAnswerComment2P : global::HutongGames.PlayMaker.FsmStateAction
	{
		public global::HutongGames.PlayMaker.FsmEvent AllSame;
		public global::HutongGames.PlayMaker.FsmEvent AllDifferent;
		public global::HutongGames.PlayMaker.FsmEvent NoOneAnswered;
		public global::HutongGames.PlayMaker.FsmEvent Reveal;
		public GetPreAnswerComment2P() {  }
		public override void OnEnter()
		{
			int num = global::KnowledgeIsPower.CommentaryApi.AmountOfPlayersInGame();
			int num2 = global::KnowledgeIsPower.CommentaryApi.AmountOfPlayersAnswered();
			int num3 = global::KnowledgeIsPower.CommentaryApi.AmountOfPlayersOnPopularAnswer();
			global::KnowledgeIsPower.CommentaryApi.CommentarySplit answerSplit = global::KnowledgeIsPower.CommentaryApi.GetAnswerSplit();
			global::HutongGames.PlayMaker.FsmEvent fsmEvent;
			if (num2 == 0)
			{
				fsmEvent = NoOneAnswered;
			}
			else if (num3 == num)
			{
				fsmEvent = AllSame;
			}
			else if (answerSplit == global::KnowledgeIsPower.CommentaryApi.CommentarySplit.TwoWay)
			{
				fsmEvent = AllDifferent;
			}
			else
			{
				fsmEvent = Reveal;
			}
			base.Fsm.Event(fsmEvent);
			Finish();
		}
	}
}
