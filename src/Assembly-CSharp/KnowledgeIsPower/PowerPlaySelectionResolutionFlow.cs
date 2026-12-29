namespace KnowledgeIsPower
{
	public class PowerPlaySelectionResolutionFlow : global::KnowledgeIsPower.FlowBase
	{
		public PowerPlaySelectionResolutionFlow() { }
		public static global::System.Collections.IEnumerator PowerPlaySelectionResolutionFlow_Internal()
		{
			global::KnowledgeIsPower.ServerRequestPowerPlayChoice requestMessage = global::Wish.Core.Singleton<global::MessageFactory>.Instance.Factory.GetMember<global::KnowledgeIsPower.ServerRequestPowerPlayChoice>();
			global::Wish.Core.Singleton<global::TargetClientState>.Instance.SendToAllActiveClients(requestMessage);
			global::Wish.Core.Singleton<global::MessageFactory>.Instance.Factory.ReturnMember(requestMessage);
			FlowBase.s_DefaultTimer.StopTimer();
			yield return global::CoroutineManager.FireCoroutine<global::KnowledgeIsPower.PowerPlayRevealFlow>(global::KnowledgeIsPower.AllPlayersAnswered.AllPlayersAnsweredFlow_Internal(global::KnowledgeIsPower.AllPlayersAnswered.PlayersAnsweredType.kPowerPlay, false, false), global::CoroutineManager.GameState.kIngame);
			global::Wish.Core.Singleton<global::TargetClientState>.Instance.SetHoldingScreen(string.Empty, global::NetworkLibrary.eHoldingScreenType.LOOK_AT_TV);
			if (OnPowerPlaysUsed != null)
			{
				OnPowerPlaysUsed();
			}
			global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.PlayerPipManager>.Instance.ToggleAllPiPs(false);
			FlowBase.s_QuestionBar.HideQuestionBar();
		}
		public static event global::System.Action OnPowerPlaysUsed;
	}
}
