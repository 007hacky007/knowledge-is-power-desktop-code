namespace KnowledgeIsPower
{
	public class IdentScene : global::KnowledgeIsPower.WishScene
	{
		private static readonly int OutState = global::UnityEngine.Animator.StringToHash("Out");
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Animation m_animationClip;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Animator m_identController;
		private bool m_waitingForFinish;
		public IdentScene()
		{
			m_waitingForFinish = true;
			m_useLightData = true;
		}
		public override void OnLoaded()
		{
			global::UnityEngine.Object.DontDestroyOnLoad(this);
			gameObject.transform.SetParent(global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.StartupFlow>.Instance.DeleteOnComplete.transform, true);
		}
		public global::System.Collections.IEnumerator RunFlow()
		{
			global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.SceneManager>.Instance.SetSceneActive(global::KnowledgeIsPower.SceneLoad.Ident, true);
			global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.CameraManager>.Instance.SwitchCamera(global::KnowledgeIsPower.CameraType.Ident);
			m_identController.GetBehaviour<global::KnowledgeIsPower.AnimationStateChange>().StateExited += IdentFinished;
			while (m_waitingForFinish)
			{
				yield return false;
			}
			m_identController.GetBehaviour<global::KnowledgeIsPower.AnimationStateChange>().StateExited -= IdentFinished;
		}
		private void IdentFinished(global::UnityEngine.Animator animator, global::UnityEngine.AnimatorStateInfo info, int layer)
		{
			if (info.shortNameHash == OutState)
			{
				m_waitingForFinish = false;
			}
		}
	}
}
