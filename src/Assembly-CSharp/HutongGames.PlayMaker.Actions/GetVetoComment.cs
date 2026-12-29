namespace HutongGames.PlayMaker.Actions
{
	public class GetVetoComment : global::HutongGames.PlayMaker.FsmStateAction
	{
		public global::HutongGames.PlayMaker.FsmEvent Veto;
		public global::HutongGames.PlayMaker.FsmEvent VetoSingle;
		public global::HutongGames.PlayMaker.FsmEvent VetoMinority;
		public global::HutongGames.PlayMaker.FsmEvent VetoSplit;
		public global::HutongGames.PlayMaker.FsmEvent VetoMajority;
		public global::HutongGames.PlayMaker.FsmEvent VetoAlreadySelected;
		public GetVetoComment() { }
		public override void OnEnter()
		{
			int num = global::KnowledgeIsPower.CommentaryApi.AmountOfPlayersInGame();
			int num2 = global::KnowledgeIsPower.CommentaryApi.AmountOfPlayersSelectedDoor();
			int totalPlayersPicked = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.QuestionManager>.Instance.GetCurrentChoice().TotalPlayersPicked; // KIP-VERIFY: current choice players-picked count (inlined field chain)
			global::KnowledgeIsPower.CommentaryApi.AmountOfSelectedDoors();
			global::KnowledgeIsPower.CommentaryApi.CommentarySplit selectedCategorySplit = global::KnowledgeIsPower.CommentaryApi.GetSelectedCategorySplit();
			global::KnowledgeIsPower.CommentaryApi.AmountOfPlayersOnLeastPopularDoor();
			global::HutongGames.PlayMaker.FsmEvent fsmEvent;
			if (totalPlayersPicked == num)
			{
				fsmEvent = VetoAlreadySelected;
			}
			else if (totalPlayersPicked == 1)
			{
				fsmEvent = VetoSingle;
			}
			else if (num2 / 2 < totalPlayersPicked)
			{
				fsmEvent = VetoMajority;
			}
			else if (selectedCategorySplit != global::KnowledgeIsPower.CommentaryApi.CommentarySplit.None)
			{
				fsmEvent = VetoSplit;
			}
			else if (totalPlayersPicked < num2 / 2)
			{
				fsmEvent = VetoMinority;
			}
			else
			{
				fsmEvent = Veto;
			}
			base.Fsm.Event(fsmEvent);
			Finish();
		}
	}
}
