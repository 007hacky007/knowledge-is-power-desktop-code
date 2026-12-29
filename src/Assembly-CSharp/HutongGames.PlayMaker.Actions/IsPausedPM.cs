namespace HutongGames.PlayMaker.Actions
{
	public class IsPausedPM : global::HutongGames.PlayMaker.FsmStateAction
	{
		public global::HutongGames.PlayMaker.FsmEvent continueEvent;
		public global::HutongGames.PlayMaker.FsmEvent pausedEvent;
		public IsPausedPM() {  }
		private bool paused;
		public override void Reset()
		{
			continueEvent = null;
			pausedEvent = null;
		}
		private void TestPause()
		{
			if (global::KnowledgeIsPower.Singleton<global::PauseGame>.Instance.CanPause && global::KnowledgeIsPower.Singleton<global::PauseGame>.Instance.Paused) // KIP-VERIFY: field offsets 0x19/0x18 mapped to CanPause/Paused
			{
				if (paused)
				{
					return;
				}
				base.Fsm.Event(pausedEvent);
				paused = true;
			}
			else
			{
				base.Fsm.Event(continueEvent);
			}
			Finish();
		}
		public override void OnUpdate()
		{
			TestPause();
		}
		public override void OnEnter()
		{
			TestPause();
		}
	}
}
