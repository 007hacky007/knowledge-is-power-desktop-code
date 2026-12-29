namespace KnowledgeIsPower
{
	public class CreditsSingleColumnView : global::KnowledgeIsPower.CreditsView<global::SingleColumnCreditsLine>
	{
		[global::UnityEngine.SerializeField]
		private global::TMPro.TextMeshProUGUI m_textMeshPro;
		public CreditsSingleColumnView()
		{
		}
		public override void PopulateView(global::SingleColumnCreditsLine creditsLine)
		{
			m_textMeshPro.text = creditsLine.Text;
		}
	}
}
