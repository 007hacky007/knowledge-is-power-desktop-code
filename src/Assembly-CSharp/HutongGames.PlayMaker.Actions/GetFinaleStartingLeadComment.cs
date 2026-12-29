namespace HutongGames.PlayMaker.Actions
{
	public class GetFinaleStartingLeadComment : global::HutongGames.PlayMaker.FsmStateAction
	{
		public global::HutongGames.PlayMaker.FsmEvent BigLead;
		public global::HutongGames.PlayMaker.FsmEvent SmallLead;
		public global::HutongGames.PlayMaker.FsmEvent JointLead;
		public global::HutongGames.PlayMaker.FsmInt m_NumberOfLeadingPlayers;
		public global::HutongGames.PlayMaker.FsmInt m_WinningPlayer;
		public global::HutongGames.PlayMaker.FsmString m_WinningPlayerUID;
		public GetFinaleStartingLeadComment()
		{
			m_WinningPlayer = -1;
		}
		public override void OnEnter()
		{
			int playerID = m_WinningPlayer.Value;
			string playerUID = m_WinningPlayerUID.Value;
			int numberOfWinningPlayers = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.KIPPlayerManager>.Instance.GetNumberOfWinningPlayers(ref playerID, out playerUID);
			int sizeOfLead = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.KIPPlayerManager>.Instance.GetSizeOfLead();
			m_WinningPlayerUID.Value = playerUID;
			m_WinningPlayer.Value = playerID;
			global::HutongGames.PlayMaker.FsmEvent fsmEvent;
			if (numberOfWinningPlayers < 2)
			{
				if (sizeOfLead < 800)
				{
					fsmEvent = SmallLead;
				}
				else
				{
					fsmEvent = BigLead;
				}
			}
			else
			{
				fsmEvent = JointLead;
			}
			base.Fsm.Event(fsmEvent);
			Finish();
		}
	}
}
