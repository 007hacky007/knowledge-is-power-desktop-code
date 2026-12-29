namespace HutongGames.PlayMaker.Actions
{
	public class GetAnswerRevealComment2P : global::HutongGames.PlayMaker.FsmStateAction
	{
		public global::HutongGames.PlayMaker.FsmEvent AllCorrectEarlyQuestion;
		public global::HutongGames.PlayMaker.FsmEvent AllCorrect;
		public global::HutongGames.PlayMaker.FsmEvent OneCorrect;
		public global::HutongGames.PlayMaker.FsmEvent AllWrong;
		public global::HutongGames.PlayMaker.FsmEvent NoOneAnswered;
		public GetAnswerRevealComment2P() { }
		public override void OnEnter()
		{
			int num = global::KnowledgeIsPower.CommentaryApi.AmountOfPlayersInGame();
			int num2 = global::KnowledgeIsPower.CommentaryApi.AmountOfPlayersOnCorrectAnswer();
			global::KnowledgeIsPower.CommentaryApi.AmountOfPlayersOnLeastPopularAnswer();
			int num3 = global::KnowledgeIsPower.CommentaryApi.AmountOfPlayersAnswered();
			int currentIterationOfGame = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.RoundManager>.Instance.CurrentIterationOfGame;
			global::HutongGames.PlayMaker.FsmEvent fsmEvent;
			if (num3 == 0)
			{
				fsmEvent = NoOneAnswered;
			}
			else if (num2 == num)
			{
				if (currentIterationOfGame == 0)
				{
					fsmEvent = AllCorrectEarlyQuestion;
				}
				else
				{
					fsmEvent = AllCorrect;
				}
			}
			else if (num2 == 0)
			{
				fsmEvent = AllWrong;
			}
			else
			{
				if (num2 != 1)
				{
					return;
				}
				fsmEvent = OneCorrect;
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
