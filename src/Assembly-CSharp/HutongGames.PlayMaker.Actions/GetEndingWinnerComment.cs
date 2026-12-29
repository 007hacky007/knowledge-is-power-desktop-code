namespace HutongGames.PlayMaker.Actions
{
	public class GetEndingWinnerComment : global::HutongGames.PlayMaker.FsmStateAction
	{
		public global::HutongGames.PlayMaker.FsmEvent LeaderWon;
		public global::HutongGames.PlayMaker.FsmEvent MiddlingPlaceWon;
		public global::HutongGames.PlayMaker.FsmEvent LastPlaceWon;
		public global::HutongGames.PlayMaker.FsmEvent RevealCloseMatch;
		public global::HutongGames.PlayMaker.FsmEvent RevealBigLead;
		public global::HutongGames.PlayMaker.FsmEvent RevealNormal;
		public global::HutongGames.PlayMaker.FsmString FirstPlacePlayerID;
		public GetEndingWinnerComment() { }
		public override void OnEnter()
		{
			string winnerPlayerID = null;
			int num = global::KnowledgeIsPower.CommentaryApi.AmountOfPlayersInGame();
			int num2 = global::KnowledgeIsPower.CommentaryApi.WinnerStartingPosition();
			global::KnowledgeIsPower.CommentaryApi.CurrentFinaleLeaderID(out winnerPlayerID);
			FirstPlacePlayerID.Value = winnerPlayerID;
			int num3 = global::KnowledgeIsPower.CommentaryApi.SizeOfStepLead();
			if (num3 >= 7)
			{
				base.Fsm.Event(RevealBigLead);
			}
			else if (num3 < 2)
			{
				base.Fsm.Event(RevealCloseMatch);
			}
			if (num2 == 1)
			{
				base.Fsm.Event(LeaderWon);
			}
			if (num2 <= 3)
			{
				base.Fsm.Event(MiddlingPlaceWon);
			}
			if (num2 == num)
			{
				base.Fsm.Event(LastPlaceWon);
			}
			base.Fsm.Event(RevealNormal);
			Finish();
		}
	}
}
