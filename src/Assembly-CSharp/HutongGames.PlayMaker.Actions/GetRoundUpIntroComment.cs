namespace HutongGames.PlayMaker.Actions
{
	public class GetRoundUpIntroComment : global::HutongGames.PlayMaker.FsmStateAction
	{
		public global::HutongGames.PlayMaker.FsmEvent FirstRoundIntro;
		public global::HutongGames.PlayMaker.FsmEvent SecondRoundIntro;
		public global::HutongGames.PlayMaker.FsmEvent ThirdRoundIntro;
		public GetRoundUpIntroComment() { }
		public override void OnEnter()
		{
			int num = global::KnowledgeIsPower.CommentaryApi.AmountOfChallengesPlayed();
			global::HutongGames.PlayMaker.FsmEvent fsmEvent;
			if (num == 2)
			{
				fsmEvent = SecondRoundIntro;
			}
			else if (num == 1)
			{
				fsmEvent = FirstRoundIntro;
			}
			else
			{
				fsmEvent = ThirdRoundIntro;
			}
			base.Fsm.Event(fsmEvent);
			Finish();
		}
	}
}
