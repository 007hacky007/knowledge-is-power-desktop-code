namespace KnowledgeIsPower
{
	public class TriviaScoringFlow : global::KnowledgeIsPower.FlowBase
	{
		public TriviaScoringFlow() { }

		public static global::System.Collections.IEnumerator TriviaScoringFlow_Internal()
		{
			global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.KIPPlayerManager>.Instance.ResetIterationState();
			yield return global::CoroutineManager.FireCoroutine<global::KnowledgeIsPower.TriviaScoringFlow>(WaitForSpeechToFinishOrTimeout(), global::CoroutineManager.GameState.kIngame);
			FlowBase.s_QuestionBar.HideQuestionBar();
		}
	}
}
