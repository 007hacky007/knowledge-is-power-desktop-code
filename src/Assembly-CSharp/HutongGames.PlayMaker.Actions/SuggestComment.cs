namespace HutongGames.PlayMaker.Actions
{
	public class SuggestComment : global::HutongGames.PlayMaker.FsmStateAction
	{
		[global::HutongGames.PlayMaker.RequiredFieldAttribute]
		public global::HutongGames.PlayMaker.FsmString commentName;
		public global::KnowledgeIsPower.CommentaryManager.CommentType commentType;
		public bool clearSuggestedComments;
		public bool missingCommentIsAnError;
		public global::HutongGames.PlayMaker.FsmString m_PlayerID;
		public bool m_ForceComment;
		public bool m_3D;
		public global::KnowledgeIsPower.CommentaryManager.CommentSpeaker commentSpeaker;
		public SuggestComment()
		{
			clearSuggestedComments = true;
			missingCommentIsAnError = true;
			m_PlayerID = string.Empty;
		}
		public override void Reset()
		{
			commentName = null;
			commentType = (global::KnowledgeIsPower.CommentaryManager.CommentType)0;
			clearSuggestedComments = true;
			missingCommentIsAnError = true;
		}
		public override void OnEnter()
		{
			global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.CommentaryManager>.Instance.SuggestComment(commentName.Value, commentType, clearSuggestedComments, missingCommentIsAnError, m_PlayerID.Value, m_ForceComment, m_3D, commentSpeaker);
			Finish();
		}
	}
}
