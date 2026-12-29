namespace HutongGames.PlayMaker.Actions
{
	public class GetNumberOfPlayers : global::HutongGames.PlayMaker.FsmStateAction
	{
		public global::HutongGames.PlayMaker.FsmInt m_NumberOfPlayers;
		public GetNumberOfPlayers() { }
		public override void OnEnter()
		{
			m_NumberOfPlayers.Value = global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance.GetCount();
			Finish();
		}
	}
}
