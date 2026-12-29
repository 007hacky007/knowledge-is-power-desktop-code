namespace KnowledgeIsPower
{
	public class CreditsSingleColumnSmallView : global::KnowledgeIsPower.CreditsView<global::SingleColumnSmallCreditsLine>
	{
		[global::UnityEngine.SerializeField]
		private global::TMPro.TextMeshProUGUI m_textMeshPro;
		public CreditsSingleColumnSmallView()
		{
		}
		public override void PopulateView(global::SingleColumnSmallCreditsLine creditsLine)
		{
			m_textMeshPro.text = creditsLine.Text;
		}
	}
}
