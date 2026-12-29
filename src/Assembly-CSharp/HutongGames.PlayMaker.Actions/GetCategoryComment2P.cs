namespace HutongGames.PlayMaker.Actions
{
	public class GetCategoryComment2P : global::HutongGames.PlayMaker.FsmStateAction
	{
		public global::HutongGames.PlayMaker.FsmEvent FullConsensus;
		public global::HutongGames.PlayMaker.FsmEvent CategorySelected;
		public GetCategoryComment2P() { }
		public override void OnEnter()
		{
			int num = global::KnowledgeIsPower.CommentaryApi.AmountOfPlayersWhoVetoed();
			int num2 = global::KnowledgeIsPower.CommentaryApi.AmountOfPlayersInGame();
			int totalPlayersPicked = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.QuestionManager>.Instance.GetCurrentChoice().TotalPlayersPicked; // KIP-VERIFY: current choice players-picked count (inlined field chain)
			global::KnowledgeIsPower.CommentaryApi.AmountOfSelectedDoors();
			global::KnowledgeIsPower.CommentaryApi.AmountOfPlayersWhoSelectedADoor();
			global::KnowledgeIsPower.CommentaryApi.CommentarySplit selectedCategorySplit = global::KnowledgeIsPower.CommentaryApi.GetSelectedCategorySplit();
			if (num < 1 && selectedCategorySplit == global::KnowledgeIsPower.CommentaryApi.CommentarySplit.None)
			{
				global::HutongGames.PlayMaker.FsmEvent fsmEvent;
				if (totalPlayersPicked == num2)
				{
					fsmEvent = FullConsensus;
				}
				else
				{
					fsmEvent = CategorySelected;
				}
				base.Fsm.Event(fsmEvent);
			}
			else
			{
				Finish();
			}
			Finish();
		}
	}
}
