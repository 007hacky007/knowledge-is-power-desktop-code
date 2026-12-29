namespace HutongGames.PlayMaker.Actions
{
	public class LineUpAvatarsInPowerPlayFormation : global::HutongGames.PlayMaker.FsmStateAction
	{
		public int m_PlayerCount;
		public bool m_Close;
		public bool m_FromOffscreen;
		public global::KnowledgeIsPower.AvatarController.AvatarIdleState avatarIdleState;
		public LineUpAvatarsInPowerPlayFormation()
		{
			m_PlayerCount = 6;
			m_Close = true;
			m_FromOffscreen = true;
		}
		public override void OnEnter()
		{
			base.Fsm.GameObject.GetComponent<global::KnowledgeIsPower.PowerPlayScene>().LineUpAvatarsInPowerPlayFormation(true, m_Close, m_FromOffscreen, avatarIdleState, m_PlayerCount);
			Finish();
		}
	}
}
