namespace HutongGames.PlayMaker.Actions
{
	public class GetCategoryIntroComment : global::HutongGames.PlayMaker.FsmStateAction
	{
		public global::HutongGames.PlayMaker.FsmEvent ChallengeRound;
		public global::HutongGames.PlayMaker.FsmEvent FirstRoundFirstQuestion;
		public global::HutongGames.PlayMaker.FsmEvent FirstRoundSecondQuestion;
		public global::HutongGames.PlayMaker.FsmEvent SecondRoundFirstQuestion;
		public global::HutongGames.PlayMaker.FsmEvent ThirdRoundFirstQuestion;
		public global::HutongGames.PlayMaker.FsmEvent SelectCategory;
		public global::HutongGames.PlayMaker.FsmEvent Finale;
		public GetCategoryIntroComment() { }
		public override void OnEnter()
		{
			global::HutongGames.PlayMaker.FsmEvent fsmEvent;
			if (!global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.RoundManager>.Instance.CurrentRoundPair.m_isChallenge)
			{
				switch (global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.RoundManager>.Instance.CurrentIterationOfGame)
				{
				case 0:
					fsmEvent = FirstRoundFirstQuestion;
					break;
				case 1:
					fsmEvent = FirstRoundSecondQuestion;
					break;
				case 4:
					fsmEvent = SecondRoundFirstQuestion;
					break;
				case 7:
					fsmEvent = ThirdRoundFirstQuestion;
					break;
				case 11:
					fsmEvent = Finale;
					break;
				default:
					fsmEvent = SelectCategory;
					break;
				}
			}
			else
			{
				fsmEvent = ChallengeRound;
			}
			base.Fsm.Event(fsmEvent);
			Finish();
		}
	}
}
