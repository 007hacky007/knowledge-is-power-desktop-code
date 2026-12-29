namespace KnowledgeIsPower
{
	public class WobblyText : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::TMPro.TextMeshProUGUI m_Label;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AnimationCurve m_AnimationCurve;
		private float m_Time;
		private float m_EndTime;
		private global::UnityEngine.Vector2 m_Offset;
		public WobblyText()
		{
			m_Offset = global::UnityEngine.Vector2.zero;
		}

		private void OnEnable()
		{
			m_Time = 0f;
			m_EndTime = m_AnimationCurve[m_AnimationCurve.length - 1].time;
		}

		private void Update()
		{
			float x = m_AnimationCurve.Evaluate(m_Time);
			m_Offset.x = x;
			m_Offset.y = x;
			m_Label.fontSharedMaterial.SetTextureOffset("_OutlineTex", m_Offset);
			m_Time += global::UnityEngine.Time.deltaTime;
			if (m_EndTime <= m_Time)
			{
				m_Time = 0f;
			}
		}
	}
}
