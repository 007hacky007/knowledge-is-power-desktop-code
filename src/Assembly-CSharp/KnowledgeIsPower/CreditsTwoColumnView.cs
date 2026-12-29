namespace KnowledgeIsPower
{
	public class CreditsTwoColumnView : global::KnowledgeIsPower.CreditsView<global::TwoColumnsCreditsLine>
	{
		[global::UnityEngine.SerializeField]
		private global::TMPro.TextMeshProUGUI m_header;
		[global::UnityEngine.SerializeField]
		private global::TMPro.TextMeshProUGUI m_text;
		public CreditsTwoColumnView() { }
		public override void PopulateView(global::TwoColumnsCreditsLine creditsLine)
		{
			m_header.text = creditsLine.Header;
			m_text.text = creditsLine.Text;
		}
	}
}
