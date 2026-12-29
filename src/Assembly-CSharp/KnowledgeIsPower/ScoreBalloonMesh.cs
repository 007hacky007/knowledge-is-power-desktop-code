namespace KnowledgeIsPower
{
	[global::System.Serializable]
	public class ScoreBalloonMesh : object
	{
		[global::UnityEngine.SerializeField]
		private int m_number;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Mesh m_score;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Mesh m_pop;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Material m_material;
		public ScoreBalloonMesh()
		{
		}
		public global::UnityEngine.Mesh Score
		{
			get
			{
				return m_score;
			}
		}
		public int Number
		{
			get
			{
				return m_number;
			}
		}
		public global::UnityEngine.Mesh Pop
		{
			get
			{
				return m_pop;
			}
		}
		public global::UnityEngine.Material Material
		{
			get
			{
				return m_material;
			}
		}
	}
}
