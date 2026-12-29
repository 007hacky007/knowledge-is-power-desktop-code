namespace KnowledgeIsPower
{
	public class PodiumReferences : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::TMPro.TextMeshProUGUI m_namePlate;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.RawImage m_photo;
		[global::UnityEngine.SerializeField]
		private global::TMPro.TextMeshProUGUI m_scoreLabel;
		public PodiumReferences()
		{
		}
		public global::TMPro.TextMeshProUGUI NamePlate
		{
			get
			{
				return m_namePlate;
			}
			set
			{
				m_namePlate = value;
			}
		}
		public global::UnityEngine.UI.RawImage Photo
		{
			get
			{
				return m_photo;
			}
			set
			{
				m_photo = value;
			}
		}
		public global::TMPro.TextMeshProUGUI ScoreLabel
		{
			get
			{
				return m_scoreLabel;
			}
			set
			{
				m_scoreLabel = value;
			}
		}
	}
}
