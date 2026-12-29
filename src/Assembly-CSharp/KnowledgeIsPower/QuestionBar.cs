namespace KnowledgeIsPower
{
	public class QuestionBar : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::TMPro.TextMeshProUGUI m_QuestionText;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject m_Shadow;
		public QuestionBar() { }
		public void ShowQuestionBar(string questionText)
		{
			m_QuestionText.text = questionText;
			m_QuestionText.gameObject.SetActive(true);
			if ((bool)m_Shadow)
			{
				m_Shadow.SetActive(true);
			}
		}

		public void HideQuestionBar()
		{
			m_QuestionText.gameObject.SetActive(false);
			m_QuestionText.text = string.Empty;
			if ((bool)m_Shadow)
			{
				m_Shadow.SetActive(false);
			}
		}

		private void Awake()
		{
			if ((bool)m_Shadow)
			{
				m_Shadow.SetActive(false);
			}
		}
	}
}
