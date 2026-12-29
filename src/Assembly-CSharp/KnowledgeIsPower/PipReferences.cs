namespace KnowledgeIsPower
{
	public class PipReferences : global::UnityEngine.MonoBehaviour
	{
		private global::KnowledgeIsPower.PipReferences.PanelType panelType;
		private global::UnityEngine.Material m_materialInstance;
		[global::UnityEngine.SerializeField]
		private global::TMPro.TextMeshProUGUI m_namePlate;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.RawImage m_photo;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.Image m_Panel;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.Image m_StandardPanel;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.Image m_WinPanel;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.Image m_LosePanel;
		[global::UnityEngine.SerializeField]
		private global::KnowledgeIsPower.Label_Spacer m_scoreLabel;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject[] m_awayObjects;
		[global::UnityEngine.SerializeField]
		private global::TMPro.TextMeshProUGUI m_awayLabel;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.Image m_outlineImage;
		public PipReferences() { }
		private void Awake()
		{
			m_materialInstance = global::UnityEngine.Object.Instantiate<global::UnityEngine.Material>(m_photo.material);
			m_Panel = m_StandardPanel;
			m_Panel.enabled = true;
			m_WinPanel.enabled = false;
			m_LosePanel.enabled = false;
			m_Panel.material = m_materialInstance;
			m_photo.material = m_materialInstance;
		}
		public void SwitchPanel(global::KnowledgeIsPower.PipReferences.PanelType type)
		{
			switch (type)
			{
			case global::KnowledgeIsPower.PipReferences.PanelType.Standard:
				m_Panel = m_StandardPanel;
				m_StandardPanel.enabled = true;
				m_WinPanel.enabled = false;
				m_LosePanel.enabled = false;
				break;
			case global::KnowledgeIsPower.PipReferences.PanelType.Win:
				m_Panel = m_WinPanel;
				m_StandardPanel.enabled = false;
				m_WinPanel.enabled = true;
				m_LosePanel.enabled = false;
				break;
			case global::KnowledgeIsPower.PipReferences.PanelType.Lose:
				m_Panel = m_LosePanel;
				m_StandardPanel.enabled = false;
				m_WinPanel.enabled = false;
				m_LosePanel.enabled = true;
				break;
			}
			m_Panel.material = m_materialInstance;
		}
		public global::TMPro.TextMeshProUGUI NamePlate()
		{
			return m_namePlate;
		}
		public global::UnityEngine.UI.RawImage Photo()
		{
			return m_photo;
		}
		public global::UnityEngine.UI.Image Panel()
		{
			return m_Panel;
		}
		public global::UnityEngine.Material[] GreyscaleMaterials()
		{
			return new global::UnityEngine.Material[2] { m_photo.material, m_Panel.material };
		}
		public global::KnowledgeIsPower.Label_Spacer ScoreLabel()
		{
			return m_scoreLabel;
		}
		public global::UnityEngine.GameObject[] AwayObjects()
		{
			return m_awayObjects;
		}
		public global::TMPro.TextMeshProUGUI AwayLabel()
		{
			return m_awayLabel;
		}
		public global::UnityEngine.UI.Image OutlineImage()
		{
			return m_outlineImage;
		}

		public enum PanelType : int
		{
			Standard = 0,
			Win = 1,
			Lose = 2,
		}
	}
}
