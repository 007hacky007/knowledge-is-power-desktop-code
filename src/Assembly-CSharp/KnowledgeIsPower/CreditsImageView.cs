namespace KnowledgeIsPower
{
	public class CreditsImageView : global::KnowledgeIsPower.CreditsView<global::ImageCreditsLine>
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.Image m_image;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform m_rectTrans;
		public CreditsImageView() { }
		public override void PopulateView(global::ImageCreditsLine creditsLine)
		{
			global::UnityEngine.Vector2 sizeDelta = m_rectTrans.sizeDelta;
			float width = creditsLine.Width;
			float height = creditsLine.Height;
			if (0f <= width)
			{
				sizeDelta.x = width;
			}
			if (0f <= height)
			{
				sizeDelta.y = height;
			}
			m_rectTrans.sizeDelta = sizeDelta;
			m_image.sprite = creditsLine.Sprite;
		}
	}
}
