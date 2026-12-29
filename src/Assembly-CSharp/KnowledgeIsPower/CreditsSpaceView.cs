namespace KnowledgeIsPower
{
	public class CreditsSpaceView : global::KnowledgeIsPower.CreditsView<global::SpaceCreditsLine>
	{
		[global::UnityEngine.SerializeField]
		private int m_amount;
		[global::UnityEngine.SerializeField]
		private int m_spaceSize;
		public CreditsSpaceView()
		{
			m_spaceSize = 30;
		}

		public void Awake()
		{
			SetHeight();
		}

		public override void PopulateView(global::SpaceCreditsLine creditsLine)
		{
			m_amount = m_spaceSize * creditsLine.Space;
			OnValidate();
		}

		private void SetHeight()
		{
			if (m_amount < 0)
			{
				m_amount = 0;
			}
			global::UnityEngine.RectTransform rectTransform = (global::UnityEngine.RectTransform)transform;
			global::UnityEngine.Vector2 sizeDelta = rectTransform.sizeDelta;
			sizeDelta.y = m_amount;
			rectTransform.sizeDelta = sizeDelta;
		}

		protected override void OnValidate()
		{
			SetHeight();
			base.OnValidate();
		}
	}
}
