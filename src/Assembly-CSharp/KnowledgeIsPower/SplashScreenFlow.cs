namespace KnowledgeIsPower
{
	public class SplashScreenFlow : global::KnowledgeIsPower.FlowBase
	{
		private static global::SplashScreen s_splashScreen;
		private static global::UnityEngine.UI.Image s_splashScreenBackground;
		public static global::UnityEngine.UI.Image m_SplashPlaceHolder;
		public static float m_FadeDuration = 0.7f;
		public static float m_SplashDuration = 3f;
		private static global::SplashScreen.Screen m_CurrentScreen;
		public SplashScreenFlow() { }
		public static global::System.Collections.IEnumerator SplashScreen_Internal()
		{
			s_splashScreen = global::UnityEngine.GameObject.Find("SplashUI").GetComponent<global::SplashScreen>();
			s_splashScreenBackground = s_splashScreen.transform.Find("Background").GetComponent<global::UnityEngine.UI.Image>();
			m_SplashPlaceHolder = s_splashScreen.SplashImage;
			while (global::SaveIcon.m_isSaving)
			{
				yield return null;
			}
			for (int i = 0; i < s_splashScreen.m_SplashScreens.Count; i++)
			{
				if (i == 1)
				{
					yield return global::CoroutineManager.FireCoroutine<global::KnowledgeIsPower.SplashScreenFlow>(global::KnowledgeIsPower.Singleton<global::SaveIcon>.Instance.SpinSaveIcon(true), global::CoroutineManager.GameState.kBoot);
				}
				m_CurrentScreen = s_splashScreen.m_SplashScreens[i];
				if (m_CurrentScreen.m_SonyScreenPlaceHolder)
				{
					m_CurrentScreen.m_UITexture = s_splashScreen.m_SonyScreens.GetSplashForLocal(global::KnowledgeIsPower.Singleton<global::Localisation>.Instance.CurrentLocale);
				}
				m_SplashPlaceHolder.sprite = m_CurrentScreen.m_UITexture;
				m_SplashPlaceHolder.enabled = true;
				for (int j = 0; j < m_CurrentScreen.m_TextLabels.Count; j++)
				{
					m_CurrentScreen.m_TextLabels[j].enabled = true;
				}
				yield return Fade(0f, 1f, m_FadeDuration);
				global::UnityEngine.WaitForSeconds wait = new global::UnityEngine.WaitForSeconds(m_SplashDuration);
				if (i == 0)
				{
					global::CoroutineManager.FireCoroutine<global::KnowledgeIsPower.SplashScreenFlow>(global::KnowledgeIsPower.SceneLoadFlow.SwitchGameMode(global::KnowledgeIsPower.GameMode.Ident, false), global::CoroutineManager.GameState.kBoot);
					global::CoroutineManager.FireCoroutine<global::KnowledgeIsPower.SplashScreenFlow>(global::KnowledgeIsPower.SceneLoadFlow.SwitchGameMode(global::KnowledgeIsPower.GameMode.PartyMaster, false), global::CoroutineManager.GameState.kBoot); // KIP-VERIFY: iterator class stripped in pseudocode (il2cpp_object_new with no type); assumed SwitchGameMode(PartyMaster, false)
				}
				yield return wait;
				yield return Fade(1f, 0f, m_FadeDuration);
				for (int k = 0; k < m_CurrentScreen.m_TextLabels.Count; k++)
				{
					m_CurrentScreen.m_TextLabels[k].enabled = false; // KIP-VERIFY: decompiler dropped the bool argument; false assumed (labels shown at start, hidden after fade)
				}
				m_SplashPlaceHolder.enabled = false;
			}
			yield return global::CoroutineManager.FireCoroutine<global::KnowledgeIsPower.SplashScreenFlow>(global::KnowledgeIsPower.SceneLoadFlow.WaitForGameModeSwitch(global::KnowledgeIsPower.GameMode.Ident), global::CoroutineManager.GameState.kBoot);
			yield return global::CoroutineManager.FireCoroutine<global::KnowledgeIsPower.SplashScreenFlow>(global::KnowledgeIsPower.SceneLoadFlow.WaitForGameModeSwitch(global::KnowledgeIsPower.GameMode.PartyMaster), global::CoroutineManager.GameState.kBoot);
			global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.CameraManager>.Instance.SwitchCamera(global::KnowledgeIsPower.CameraType.None);
			global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.SceneManager>.Instance.GetScene<global::KnowledgeIsPower.IdentScene>().SetLightData(); // KIP-VERIFY: vtable slot 8 of WishScene taken as SetLightData
			global::KnowledgeIsPower.IdentScene ident = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.SceneManager>.Instance.GetScene<global::KnowledgeIsPower.IdentScene>();
			s_splashScreenBackground.CrossFadeAlpha(0f, m_FadeDuration, false);
			yield return global::CoroutineManager.FireCoroutine<global::KnowledgeIsPower.GameFlow>(ident.RunFlow(), global::CoroutineManager.GameState.kBoot);
			global::KnowledgeIsPower.GameAudioManager gameAudio = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.GameAudioManager>.Instance;
			gameAudio.PlayFrontEndMusic();
			yield return FadeImage(1f, m_FadeDuration, s_splashScreenBackground);
			global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.CameraManager>.Instance.SwitchCamera(global::KnowledgeIsPower.CameraType.None);
			global::KnowledgeIsPower.GameFlow gameflow = global::UnityEngine.Object.FindObjectOfType<global::KnowledgeIsPower.GameFlow>();
			yield return global::CoroutineManager.FireCoroutine<global::KnowledgeIsPower.SplashScreenFlow>(global::KnowledgeIsPower.SceneLoadFlow.SwitchGameMode(global::KnowledgeIsPower.GameMode.FrontEnd, true), global::CoroutineManager.GameState.kBoot);
			yield return global::CoroutineManager.FireCoroutine<global::KnowledgeIsPower.SplashScreenFlow>(global::KnowledgeIsPower.SceneLoadFlow.WaitForGameModeSwitch(global::KnowledgeIsPower.GameMode.FrontEnd), global::CoroutineManager.GameState.kBoot);
			yield return global::CoroutineManager.FireCoroutine<global::KnowledgeIsPower.SplashScreenFlow>(global::KnowledgeIsPower.SceneLoadFlow.SwitchGameMode(global::KnowledgeIsPower.GameMode.Game, false), global::CoroutineManager.GameState.kBoot);
			yield return global::CoroutineManager.FireCoroutine<global::KnowledgeIsPower.SplashScreenFlow>(global::KnowledgeIsPower.SceneLoadFlow.WaitForGameModeSwitch(global::KnowledgeIsPower.GameMode.Game), global::CoroutineManager.GameState.kBoot);
			global::CoroutineManager.FireCoroutine<global::KnowledgeIsPower.GameFlow>(gameflow.StartBootFlow(), global::CoroutineManager.GameState.kBoot);
			global::UnityEngine.PostProcessing.PostProcessingProfile profile = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.CameraManager>.Instance.GetCamera(global::KnowledgeIsPower.CameraType.FrontEnd).Camera.GetComponent<global::UnityEngine.PostProcessing.PostProcessingBehaviour>().profile; // KIP-VERIFY: inlined m_cameras lookup taken as GetCamera
			profile.motionBlur.enabled = false;
			global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.SceneManager>.Instance.SetCurrentActiveSceneImmediately(global::KnowledgeIsPower.SceneLoad.FrontEnd);
			for (int n = 0; n < 10; n++)
			{
				yield return null;
			}
			global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.CameraManager>.Instance.SwitchCamera(global::KnowledgeIsPower.CameraType.FrontEnd);
			global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.SceneManager>.Instance.GetScene<global::KnowledgeIsPower.FrontEndScene>().HookUpLightShafts();
			profile.motionBlur.enabled = true;
		}
		private static void FadeScreen(float alpha)
		{
			s_splashScreen.CanvasGroup.alpha = alpha;
			for (int i = 0; i < m_CurrentScreen.m_TextLabels.Count; i++)
			{
				m_CurrentScreen.m_TextLabels[i].alpha = alpha; // KIP-VERIFY: pseudocode compares and writes m_fontColor.a; taken as TMP_Text.alpha
			}
		}
		private static global::System.Collections.IEnumerator FadeImage(float end, float time, global::UnityEngine.UI.Image image)
		{
			float runTime = 0f;
			image.CrossFadeAlpha(end, time, false);
			while (runTime < time)
			{
				runTime += global::UnityEngine.Time.deltaTime;
				yield return null;
			}
		}
		private static global::System.Collections.IEnumerator Fade(float start, float end, float time)
		{
			float runTime = 0f;
			while (runTime < time)
			{
				float alpha = global::Wish.Core.Maths.Map(0f, time, start, end, runTime);
				FadeScreen(alpha);
				yield return null;
				runTime += global::UnityEngine.Time.unscaledDeltaTime;
			}
			FadeScreen(end);
		}
	}
}
