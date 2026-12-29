namespace HutongGames.PlayMaker.Actions
{
	public class GetVetoComment2P : global::HutongGames.PlayMaker.FsmStateAction
	{
		public global::HutongGames.PlayMaker.FsmEvent Veto;
		public global::HutongGames.PlayMaker.FsmEvent VetoSingle;
		public global::HutongGames.PlayMaker.FsmEvent VetoAlreadySelected;
		public GetVetoComment2P() { }
		public override void OnEnter()
		{
			global::KnowledgeIsPower.CommentaryApi.AmountOfPlayersSelectedDoor();
			int totalPlayersPicked = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.QuestionManager>.Instance.GetCurrentChoice().TotalPlayersPicked; // KIP-VERIFY: current choice players-picked count (inlined field chain)
			global::KnowledgeIsPower.CommentaryApi.AmountOfSelectedDoors();
			global::KnowledgeIsPower.CommentaryApi.GetSelectedCategorySplit();
			global::KnowledgeIsPower.CommentaryApi.AmountOfPlayersOnLeastPopularDoor();
			global::HutongGames.PlayMaker.FsmEvent fsmEvent;
			if (totalPlayersPicked == 1)
			{
				fsmEvent = VetoSingle;
			}
			else if (totalPlayersPicked == 2)
			{
				fsmEvent = VetoAlreadySelected;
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
