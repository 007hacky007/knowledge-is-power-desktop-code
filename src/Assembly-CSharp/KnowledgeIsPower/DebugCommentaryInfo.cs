namespace KnowledgeIsPower
{
	public class DebugCommentaryInfo : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::TMPro.TextMeshProUGUI m_CommentaryFilenameLabel;
		public DebugCommentaryInfo() { }
		private void OnEnable()
		{
			global::KnowledgeIsPower.CommentaryManager instance = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.CommentaryManager>.Instance;
			if (instance != null)
			{
				instance.m_CommentaryPlayedListeners += OnCommentaryPlayed;
				instance.m_CommentaryFinishedListeners += OnCommentaryFinished;
			}
			ClearCommentaryLabel();
		}

		private void OnDisable()
		{
			global::KnowledgeIsPower.CommentaryManager instance = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.CommentaryManager>.Instance;
			if (instance != null)
			{
				instance.m_CommentaryPlayedListeners -= OnCommentaryPlayed;
				instance.m_CommentaryFinishedListeners -= OnCommentaryFinished;
			}
			ClearCommentaryLabel();
		}

		private void OnCommentaryPlayed(string commentaryFilename)
		{
			if (m_CommentaryFilenameLabel != null)
			{
				m_CommentaryFilenameLabel.text = commentaryFilename;
			}
		}

		private void OnCommentaryFinished()
		{
			ClearCommentaryLabel();
		}

		private void ClearCommentaryLabel()
		{
			if (m_CommentaryFilenameLabel != null)
			{
				m_CommentaryFilenameLabel.text = string.Empty;
			}
		}
	}
}
