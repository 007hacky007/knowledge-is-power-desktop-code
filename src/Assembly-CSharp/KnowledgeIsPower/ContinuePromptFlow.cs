namespace KnowledgeIsPower
{
	public class ContinuePromptFlow : global::KnowledgeIsPower.FlowBase
	{
		public ContinuePromptFlow() { }
		public static global::System.Collections.IEnumerator ContinuePromptFlow_Internal(bool skipContinue = false, bool showContinueText = true)
		{
			yield return global::KnowledgeIsPower.Singleton<global::WishWait>.Instance.WaitForSeconds(0.5f);
			global::KnowledgeIsPower.GameManager gameManager = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.GameManager>.Instance;
			global::Wish.Core.Singleton<global::ServerTelemetryBehaviour>.Instance.FlushEvents();
			global::Wish.Core.Singleton<global::TargetClientState>.Instance.SetCatchUpRejoiningClientsAllowed(true);
			yield return global::CoroutineManager.FireCoroutine<global::KnowledgeIsPower.ContinuePromptFlow>(global::KnowledgeIsPower.FlowBase.ShowContinueButtonAndWaitForPressed(skipContinue, showContinueText), global::CoroutineManager.GameState.kIngame);
			global::Wish.Core.Singleton<global::TargetClientState>.Instance.SetCatchUpRejoiningClientsAllowed(false);
			global::Wish.Core.Singleton<global::TargetClientState>.Instance.SetHoldingScreen(string.Empty, global::NetworkLibrary.eHoldingScreenType.LOOK_AT_TV);
			global::KnowledgeIsPower.QuestionManager questionManager = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.QuestionManager>.Instance;
			questionManager.CleanUpAfterQuestion();
			global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.PlayerPipManager>.Instance.ToggleAllPiPs(false);
		}
	}
}
