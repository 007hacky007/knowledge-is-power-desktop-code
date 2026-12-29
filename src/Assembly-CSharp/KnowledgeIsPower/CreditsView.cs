namespace KnowledgeIsPower
{
	public abstract class CreditsView : global::UnityEngine.MonoBehaviour
	{
		protected CreditsView() { }
		public abstract void PopulateView(global::ICreditsLine creditsLine);
		protected virtual void OnValidate()
		{
			global::UnityEngine.UI.LayoutRebuilder.MarkLayoutForRebuild((global::UnityEngine.RectTransform)transform);
		}
	}
}
