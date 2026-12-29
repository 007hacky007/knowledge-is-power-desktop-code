namespace KnowledgeIsPower
{
	public class ScoreBalloon : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Animation m_In;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Animation m_Pop;
		[global::UnityEngine.SerializeField]
		private string m_PopName;
		[global::UnityEngine.SerializeField]
		private string m_resetName;
		[global::UnityEngine.SerializeField]
		private global::TMPro.TextMeshPro m_answerTime;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Animation m_StopWatchAnimation;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AnimationClip m_StopWatchIn;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AnimationClip m_StopWatchOut;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject m_StopWatchObject;
		private const float m_MinY = 1.9f;
		private const float m_MaxY = 2.1f;
		private global::System.Globalization.NumberFormatInfo nfi;
		public ScoreBalloon() {
			m_PopName = string.Empty;
			m_resetName = "Balloon_RESET";
			nfi = new global::System.Globalization.CultureInfo("en-US", false).NumberFormat;
		}
		public void SetPosition(global::UnityEngine.Vector3 position, bool useRandomConstrainedY = true) {
			if (useRandomConstrainedY)
			{
				position.y = global::UnityEngine.Random.Range(1.9f, 2.1f) + position.y;
			}
			base.transform.position = position;
		}
		public void Reset() {
			m_Pop.Play(m_resetName, global::UnityEngine.PlayMode.StopAll);
			m_answerTime.text = string.Empty;
		}
		public float In() {
			m_Pop.Play(m_PopName, global::UnityEngine.PlayMode.StopAll);
			global::UnityEngine.AnimationState animationState = m_Pop[m_PopName];
			animationState.normalizedTime = 0f;
			animationState.speed = 0f;
			m_In.Play();
			return m_In.clip.length;
		}
		public float Pop() {
			global::CoroutineManager.FireCoroutine<global::KnowledgeIsPower.ScoreBalloon>(InterpolatePop(), global::CoroutineManager.GameState.kIngame);
			return m_Pop[m_PopName].length;
		}
		public void SetAnswerTime(double time) {
			if (time < 0.0)
			{
				m_StopWatchObject.SetActive(true);
				m_StopWatchAnimation.Play(m_StopWatchOut.name);
				return;
			}
			nfi.NumberDecimalDigits = 2;
			m_StopWatchObject.SetActive(true);
			m_StopWatchAnimation.Play(m_StopWatchIn.name);
			m_answerTime.text = time.ToString("N", nfi);
		}
		public void ResetStopWatch() {
			m_StopWatchObject.SetActive(false);
		}
		public void ToggleAnswerTime(bool value) {
			m_StopWatchObject.SetActive(true);
			m_StopWatchAnimation.Play(value ? m_StopWatchIn.name : m_StopWatchOut.name);
		}
		private global::System.Collections.IEnumerator InterpolatePop() {
			global::UnityEngine.AnimationState clip = m_Pop[m_PopName];
			float length = clip.length;
			for (float time = 0f; time < length; time += global::UnityEngine.Time.deltaTime)
			{
				float interp = time / length;
				float lerp = global::UnityEngine.Mathf.Floor(global::UnityEngine.Mathf.Clamp01(interp) * 10f) / 10f;
				m_Pop.enabled = false;
				m_Pop.enabled = true;
				m_Pop.Play(m_PopName, global::UnityEngine.PlayMode.StopSameLayer);
				clip.normalizedTime = lerp;
				clip.speed = 0f;
				yield return null;
			}
			base.gameObject.SetActive(false);
		}
	}
}
