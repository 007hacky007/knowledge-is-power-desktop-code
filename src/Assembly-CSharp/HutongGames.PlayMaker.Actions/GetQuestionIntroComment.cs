namespace HutongGames.PlayMaker.Actions
{
	public class GetQuestionIntroComment : global::HutongGames.PlayMaker.FsmStateAction
	{
		public global::HutongGames.PlayMaker.FsmEvent QuestionIntroFirst;
		public global::HutongGames.PlayMaker.FsmEvent QuestionIntro;
		public global::HutongGames.PlayMaker.FsmEvent QuestionIntroPointParty;
		public global::HutongGames.PlayMaker.FsmEvent QuestionIntroPointPartyDouble;
		public global::HutongGames.PlayMaker.FsmEvent QuestionIntroPointPartyMulti;
		public GetQuestionIntroComment() { }
		public override void OnEnter()
		{
			global::HutongGames.PlayMaker.FsmEvent fsmEvent;
			if (global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.RoundManager>.Instance.CurrentIterationOfGame == 0)
			{
				fsmEvent = QuestionIntroFirst;
			}
			else
			{
				int currentFlashPointsIteration = global::KnowledgeIsPower.PowerPlayRevealFlow.CurrentFlashPointsIteration;
				if (currentFlashPointsIteration == 2)
				{
					fsmEvent = QuestionIntroPointPartyDouble;
				}
				else if (currentFlashPointsIteration == 1)
				{
					fsmEvent = QuestionIntroPointParty;
				}
				else if (currentFlashPointsIteration < 3)
				{
					fsmEvent = QuestionIntro;
				}
				else
				{
					fsmEvent = QuestionIntroPointPartyMulti;
				}
			}
			base.Fsm.Event(fsmEvent);
			Finish();
		}
	}
}
