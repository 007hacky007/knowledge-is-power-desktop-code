namespace KnowledgeIsPower
{
	public class HandBoardView : global::UnityEngine.MonoBehaviour
	{
		private const string Reset = "HandBoard_RESET";
		private const string In = "HandBoard_IN";
		private const string Timer = "HandBoard_TIMER";
		private const string Out = "HandBoard_TIMER_OUT";
		private const string Question = "HandBoard_TIMER_QUESTION";
		private const string QuestionOut = "HandBoard_TIMER_OUT_QUESTION";
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Animation m_handBoardAnimation;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject m_modelObject;
		[global::UnityEngine.SerializeField]
		private global::TMPro.TextMeshProUGUI m_lookAtPhoneLabel;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject m_lightRig;
		private bool m_isQuestion;
		private global::UnityEngine.AnimationState animName;
		private float animSpeed = -1f;
		public HandBoardView() { }
		private void OnEnable()
		{
			global::KnowledgeIsPower.Singleton<global::PauseGame>.Instance.OnPause += PauseTitleCard;
			global::KnowledgeIsPower.Singleton<global::PauseGame>.Instance.OnResume += ResumeTitleCard;
		}
		private void OnDisable()
		{
			global::KnowledgeIsPower.Singleton<global::PauseGame>.Instance.OnPause -= PauseTitleCard;
			global::KnowledgeIsPower.Singleton<global::PauseGame>.Instance.OnResume -= ResumeTitleCard;
		}
		public void SetLookAtPhoneText(string text)
		{
			m_lookAtPhoneLabel.text = text;
		}
		public global::System.Collections.IEnumerator LookAtPhone()
		{
			animName = null;
			m_modelObject.SetActive(true);
			m_lightRig.SetActive(true);
			m_handBoardAnimation.Play(Reset, global::UnityEngine.PlayMode.StopAll);
			yield return null;
			animName = m_handBoardAnimation[In];
			m_handBoardAnimation.Play(In, global::UnityEngine.PlayMode.StopAll);
			while (m_handBoardAnimation.isPlaying)
			{
				yield return null;
			}
			animName = null;
		}
		public global::System.Collections.IEnumerator ShowTimer(bool isQuestion = false, bool playFromLookAtPhone = true, float duration = 0f)
		{
			string anim = (isQuestion ? Question : Timer);
			m_isQuestion = isQuestion;
			animName = null;
			m_modelObject.SetActive(true);
			m_lightRig.SetActive(true);
			global::KnowledgeIsPower.Singleton<global::DefaultTimer>.Instance.PrepareTimer(duration); // KIP-VERIFY: inlined PrepareTimer (duration < 0.1 falls back to round answer time)
			if (playFromLookAtPhone)
			{
				animName = m_handBoardAnimation[anim];
				m_handBoardAnimation.enabled = false;
				m_handBoardAnimation.enabled = true;
				m_handBoardAnimation.Play(anim, global::UnityEngine.PlayMode.StopAll);
			}
			while (m_handBoardAnimation[anim].normalizedTime < 0.5f)
			{
				yield return null;
			}
			global::CoroutineManager.FireCoroutine<global::KnowledgeIsPower.HandBoardView>(HandBoardAnimationTimer(m_handBoardAnimation[anim]), global::CoroutineManager.GameState.kIngame);
		}
		private global::System.Collections.IEnumerator HandBoardAnimationTimer(global::UnityEngine.AnimationState state)
		{
			while (m_handBoardAnimation.IsPlaying(state.name) && state.normalizedTime < 1f)
			{
				yield return null;
			}
			if (state == animName)
			{
				animName = null;
			}
		}
		public global::System.Collections.IEnumerator ShowLookAtPhoneAndTimer(float wait, bool isQuestion = false, float duration = 0f)
		{
			yield return LookAtPhone();
			yield return global::KnowledgeIsPower.Singleton<global::WishWait>.Instance.WaitForSeconds(wait); // KIP-VERIFY: inlined pooled WaitForSecondsYield get, taken as WishWait.WaitForSeconds
			yield return ShowTimer(isQuestion, true, duration);
		}
		public global::System.Collections.IEnumerator HideTimer()
		{
			string anim = (m_isQuestion ? QuestionOut : Out);
			m_handBoardAnimation.enabled = false;
			m_handBoardAnimation.enabled = true;
			m_handBoardAnimation.Play(anim, global::UnityEngine.PlayMode.StopAll);
			animName = m_handBoardAnimation[anim];
			while (m_handBoardAnimation.isPlaying)
			{
				yield return null;
			}
			animName = null;
			m_modelObject.SetActive(false);
			m_lightRig.SetActive(false);
		}
		public void Show()
		{
			animName = null;
			m_modelObject.SetActive(true);
			m_lightRig.SetActive(true);
		}
		public void Hide()
		{
			m_modelObject.SetActive(false);
			m_lightRig.SetActive(false);
		}
		public void PauseTitleCard()
		{
			TitleCardToggle(true); // KIP-VERIFY: TitleCardToggle(true) inlined in pseudocode
		}
		public void ResumeTitleCard()
		{
			TitleCardToggle(false); // KIP-VERIFY: TitleCardToggle(false) inlined in pseudocode
		}
		private void TitleCardToggle(bool pause)
		{
			if (animName == null)
			{
				return;
			}
			float speed;
			if (pause)
			{
				speed = 0f;
				if (animName.speed > 0f)
				{
					animSpeed = animName.speed;
					speed = 0f;
				}
			}
			else
			{
				speed = animSpeed;
			}
			animName.speed = speed;
		}
	}
}
