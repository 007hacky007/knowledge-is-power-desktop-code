namespace HutongGames.PlayMaker.Actions
{
	public class GetPreAnswerComment : global::HutongGames.PlayMaker.FsmStateAction
	{
		public global::HutongGames.PlayMaker.FsmEvent AllSame;
		public global::HutongGames.PlayMaker.FsmEvent AllSameButOne;
		public global::HutongGames.PlayMaker.FsmEvent EvenSplitTwoWay;
		public global::HutongGames.PlayMaker.FsmEvent EvenSplitThreeWay;
		public global::HutongGames.PlayMaker.FsmEvent AllDifferent;
		public global::HutongGames.PlayMaker.FsmEvent NoOneAnswered;
		public global::HutongGames.PlayMaker.FsmEvent Reveal;
		public GetPreAnswerComment() { }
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
			else if (num2 == num && num3 == num - 1)
			{
				fsmEvent = AllSameButOne;
			}
			else if (answerSplit == global::KnowledgeIsPower.CommentaryApi.CommentarySplit.Anarchy && num2 > 2)
			{
				fsmEvent = AllDifferent;
			}
			else if (answerSplit == global::KnowledgeIsPower.CommentaryApi.CommentarySplit.ThreeWay)
			{
				fsmEvent = EvenSplitThreeWay;
			}
			else if (answerSplit == global::KnowledgeIsPower.CommentaryApi.CommentarySplit.TwoWay)
			{
				fsmEvent = EvenSplitTwoWay;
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
