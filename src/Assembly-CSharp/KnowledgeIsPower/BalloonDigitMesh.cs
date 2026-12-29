namespace KnowledgeIsPower
{
	[global::System.Serializable]
	public class BalloonDigitMesh : object
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Renderer m_balloonRenderer;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.MeshFilter m_balloonFilter;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.SkinnedMeshRenderer m_balloonPopRenderer;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform m_digit;
		public BalloonDigitMesh() { }
		public void SetBalloon(global::KnowledgeIsPower.ScoreBalloonMesh balloonMesh)
		{
			m_balloonFilter.sharedMesh = balloonMesh.Score;
			m_balloonPopRenderer.sharedMesh = balloonMesh.Pop;
			m_balloonRenderer.sharedMaterial = balloonMesh.Material;
			m_balloonPopRenderer.sharedMaterial = balloonMesh.Material;
		}
		public void Show()
		{
			m_digit.gameObject.SetActive(true);
			Shown = true;
		}
		public void Hide()
		{
			m_digit.gameObject.SetActive(false);
			Shown = false;
		}
		public void SetX(float x)
		{
			global::UnityEngine.Vector3 localPosition = m_digit.transform.localPosition;
			localPosition.x = x;
			m_digit.transform.localPosition = localPosition;
		}
		public global::UnityEngine.Bounds Bounds
		{
			get
			{
				return m_balloonRenderer.bounds;
			}
		}
		public bool Shown { get; private set; }
	}
}
