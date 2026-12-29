namespace KnowledgeIsPower
{
	public class CreditsTitleView : global::KnowledgeIsPower.CreditsView<global::TitleCreditsLine>
	{
		[global::UnityEngine.SerializeField]
		private global::TMPro.TextMeshProUGUI m_textMeshPro;
		public CreditsTitleView()
		{
		}
		public override void PopulateView(global::TitleCreditsLine creditsLine)
		{
			m_textMeshPro.text = creditsLine.Title;
		}
	}
}
