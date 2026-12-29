namespace HutongGames.PlayMaker.Actions
{
	public class GetCategoryRandomComment : global::HutongGames.PlayMaker.FsmStateAction
	{
		public global::HutongGames.PlayMaker.FsmEvent SplitVoteTwoWay;
		public global::HutongGames.PlayMaker.FsmEvent SplitVoteThreeWay;
		public global::HutongGames.PlayMaker.FsmEvent NoConsensus;
		public global::HutongGames.PlayMaker.FsmEvent PartialVotes;
		public global::HutongGames.PlayMaker.FsmEvent NoVotes;
		public GetCategoryRandomComment() { }
		public override void OnEnter()
		{
			int num = global::KnowledgeIsPower.CommentaryApi.AmountOfPlayersWhoVetoed();
			int num2 = global::KnowledgeIsPower.CommentaryApi.AmountOfPlayersInGame();
			global::KnowledgeIsPower.QuestionManager questionManager = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.QuestionManager>.Instance; // KIP-VERIFY: result of Instance unused in pseudocode (inlined wrapper?)
			int num3 = global::KnowledgeIsPower.CommentaryApi.AmountOfSelectedDoors();
			int num4 = global::KnowledgeIsPower.CommentaryApi.AmountOfPlayersWhoSelectedADoor();
			int currentIterationOfGame = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.RoundManager>.Instance.CurrentIterationOfGame;
			global::KnowledgeIsPower.CommentaryApi.CommentarySplit selectedCategorySplit = global::KnowledgeIsPower.CommentaryApi.GetSelectedCategorySplit();
			if (num < 1 && currentIterationOfGame != 1)
			{
				global::HutongGames.PlayMaker.FsmEvent fsmEvent;
				if (num4 < 1 || num2 <= num4)
				{
					if (num4 == 0)
					{
						fsmEvent = NoVotes;
					}
					else if (selectedCategorySplit == global::KnowledgeIsPower.CommentaryApi.CommentarySplit.ThreeWay)
					{
						fsmEvent = SplitVoteThreeWay;
					}
					else if (selectedCategorySplit == global::KnowledgeIsPower.CommentaryApi.CommentarySplit.TwoWay)
					{
						fsmEvent = SplitVoteTwoWay;
					}
					else
					{
						if (num3 != num2)
						{
							Finish();
							return;
						}
						fsmEvent = NoConsensus;
					}
				}
				else
				{
					fsmEvent = PartialVotes;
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
