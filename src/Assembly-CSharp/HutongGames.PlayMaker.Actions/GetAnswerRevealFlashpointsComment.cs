namespace HutongGames.PlayMaker.Actions
{
	public class GetAnswerRevealFlashpointsComment : global::HutongGames.PlayMaker.FsmStateAction
	{
		public global::HutongGames.PlayMaker.FsmEvent Flashpoints;
		public global::HutongGames.PlayMaker.FsmEvent FlashpointsMultiple;
		public GetAnswerRevealFlashpointsComment() { }
		public override void OnEnter()
		{
			global::HutongGames.PlayMaker.FsmEvent fsmEvent;
			if (global::KnowledgeIsPower.PowerPlayRevealFlow.CurrentFlashPointsIteration < 2)
			{
				fsmEvent = Flashpoints;
			}
			else
			{
				if (global::KnowledgeIsPower.TriviaRevealFlow.CurrentFlashPointsIteration != 1)
				{
					Finish();
					return;
				}
				fsmEvent = FlashpointsMultiple;
			}
			base.Fsm.Event(fsmEvent);
			Finish();
		}
	}
}
