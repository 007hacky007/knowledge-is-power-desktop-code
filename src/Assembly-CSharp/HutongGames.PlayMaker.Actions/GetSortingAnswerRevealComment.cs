namespace HutongGames.PlayMaker.Actions
{
	public class GetSortingAnswerRevealComment : global::HutongGames.PlayMaker.FsmStateAction
	{
		public global::HutongGames.PlayMaker.FsmEvent OneWinner;
		public global::HutongGames.PlayMaker.FsmEvent TwoWinners;
		public global::HutongGames.PlayMaker.FsmEvent MultiWinners;
		public global::HutongGames.PlayMaker.FsmEvent AllWinners;
		public global::HutongGames.PlayMaker.FsmString FirstPlacePlayerID;
		public GetSortingAnswerRevealComment() { }
		public override void OnEnter()
		{
			string winnerPlayerID;
			int maxHeight;
			int numberOfChallengeWinners = global::KnowledgeIsPower.CommentaryApi.GetNumberOfChallengeWinners(out winnerPlayerID, out maxHeight);
			int num = global::KnowledgeIsPower.CommentaryApi.AmountOfPlayersInGame();
			FirstPlacePlayerID.Value = winnerPlayerID;
			global::HutongGames.PlayMaker.FsmEvent fsmEvent;
			if (numberOfChallengeWinners < 2)
			{
				fsmEvent = OneWinner;
			}
			else if (numberOfChallengeWinners == num)
			{
				if (maxHeight < 1)
				{
					Finish();
					return;
				}
				fsmEvent = AllWinners;
			}
			else if (numberOfChallengeWinners == 2)
			{
				fsmEvent = TwoWinners;
			}
			else
			{
				fsmEvent = MultiWinners;
			}
			base.Fsm.Event(fsmEvent);
			Finish();
		}
	}
}
