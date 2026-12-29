namespace KnowledgeIsPower
{
	public class LocaliseTextMeshPro : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private string m_wishLocalisationId;
		private global::TMPro.TextMeshProUGUI m_label;
		public LocaliseTextMeshPro()
		{
			m_wishLocalisationId = string.Empty;
		}

		private void Awake()
		{
			m_label = GetComponent<global::TMPro.TextMeshProUGUI>();
			if (m_label == null)
			{
				gameObject.SetActive(false);
			}
		}

		private void Start()
		{
			m_label.text = global::Localisation.GetString(m_wishLocalisationId);
		}
	}
}
