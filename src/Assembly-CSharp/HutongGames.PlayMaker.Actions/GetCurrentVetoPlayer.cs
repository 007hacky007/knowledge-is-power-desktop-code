namespace HutongGames.PlayMaker.Actions
{
	public class GetCurrentVetoPlayer : global::HutongGames.PlayMaker.FsmStateAction
	{
		public global::HutongGames.PlayMaker.FsmString currentVetoPlayerID;
		public GetCurrentVetoPlayer() { }
		public override void OnEnter()
		{
			currentVetoPlayerID.Value = global::KnowledgeIsPower.CommentaryApi.SuccessfullVetoPlayerID();
			Finish();
		}
	}
}
