namespace HutongGames.PlayMaker.Actions
{
	public class WaitForCommentCompletion : global::HutongGames.PlayMaker.FsmStateAction
	{
		public global::HutongGames.PlayMaker.FsmEvent finishedCommentEvent;
		public WaitForCommentCompletion() { }
		public override void Reset()
		{
			finishedCommentEvent = null;
		}
		public override void OnUpdate()
		{
			if (!global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.CommentaryManager>.Instance.IsCommentCompleted() && global::KnowledgeIsPower.Singleton<global::GameTime>.Instance.Debug_GetPlaybackRate() != global::GameTime.DEBUG_PlaybackRate.FastForward) // KIP-VERIFY: field reads at +0x28 (m_CommentFinished) and +0x18 (m_DebugPlaybackRate) mapped to public getters
			{
				return;
			}
			base.Fsm.Event(finishedCommentEvent);
			Finish();
		}
	}
}
