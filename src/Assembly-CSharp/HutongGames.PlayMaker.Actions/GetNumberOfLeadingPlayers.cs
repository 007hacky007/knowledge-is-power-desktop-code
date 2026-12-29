namespace HutongGames.PlayMaker.Actions
{
	public class GetNumberOfLeadingPlayers : global::HutongGames.PlayMaker.FsmStateAction
	{
		public global::HutongGames.PlayMaker.FsmInt m_NumberOfLeadingPlayers;
		public global::HutongGames.PlayMaker.FsmInt m_WinningPlayer;
		public global::HutongGames.PlayMaker.FsmString m_WinningPlayerUID;
		public GetNumberOfLeadingPlayers()
		{
			m_WinningPlayer = -1;
		}
		public override void OnEnter()
		{
			int playerID = m_WinningPlayer.Value;
			string playerUID = m_WinningPlayerUID.Value;
			m_NumberOfLeadingPlayers.Value = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.KIPPlayerManager>.Instance.GetNumberOfWinningPlayers(ref playerID, out playerUID);
			m_WinningPlayerUID.Value = playerUID;
			m_WinningPlayer.Value = playerID;
			Finish();
		}
	}
}
