namespace KnowledgeIsPower
{
	public class GameRenderTextureManager : global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.GameRenderTextureManager>
	{
		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::UILabel> m_GuesstimateAnswerLabels;
		private global::TMPro.TextMeshPro[] m_TriviaAnswerLabels;
		private global::UnityEngine.Quaternion cachedRotation;
		public GameRenderTextureManager()
		{
			m_GuesstimateAnswerLabels = new global::System.Collections.Generic.List<global::UILabel>();
			m_TriviaAnswerLabels = new global::TMPro.TextMeshPro[4];
		}

		public void SetupGuesstimateAnswerLabel(int index, string text)
		{
		}

		public void SetupTriviaAnswerLabel(int index, string text)
		{
			if (index < 0 || index >= m_TriviaAnswerLabels.Length)
			{
				return;
			}
			if (m_TriviaAnswerLabels[index] == null)
			{
				global::UnityEngine.GameObject gameObject = global::UnityEngine.GameObject.Find("AnswerRoller_0" + (index + 1).ToString());
				if (gameObject != null)
				{
					m_TriviaAnswerLabels[index] = gameObject.GetComponentInChildren<global::TMPro.TextMeshPro>();
				}
			}
			if (m_TriviaAnswerLabels[index] != null)
			{
				m_TriviaAnswerLabels[index].text = text;
				global::KnowledgeIsPower.ScenarioColouriser instance = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.ScenarioColouriser>.Instance;
				if (instance != null)
				{
					global::UnityEngine.Color backgroundTint = instance.BackgroundTint;
					m_TriviaAnswerLabels[index].faceColor = backgroundTint; // KIP-VERIFY: inlined TMP_Text.faceColor setter (Color32 compare, SetFaceColor, SetVerticesDirty, SetMaterialDirty)
					m_TriviaAnswerLabels[index].fontSharedMaterial.SetColor("_GlowColor", backgroundTint);
				}
			}
		}

		public global::UnityEngine.Texture2D GetGuesstimateAnswerTexture(int index)
		{
			return null;
		}

		private void Awake()
		{
			base.Awake(this);
		}
	}
}
