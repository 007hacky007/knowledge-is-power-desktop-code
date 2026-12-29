namespace HutongGames.PlayMaker.Actions
{
	public class GetCurrentBetPlayer : global::HutongGames.PlayMaker.FsmStateAction
	{
		public global::HutongGames.PlayMaker.FsmString currentBetPlayerID;
		public GetCurrentBetPlayer() { }
		public override void OnEnter()
		{
			currentBetPlayerID.Value = global::KnowledgeIsPower.TriviaRevealFlow.CurrentBetPlayer;
			Finish();
		}
	}
}
