namespace KnowledgeIsPower
{
	public class SortingRoundFlow : global::KnowledgeIsPower.RoundFlow
	{
		public static event global::System.Action OnSortingQuestionAnswered;
		public static event global::System.Action OnQuestionOver;
		public static event global::System.Action OnRoundStart;
		public static event global::System.Action OnRoundEnd;
		public SortingRoundFlow() { }
		public override global::System.Collections.IEnumerator Run()
		{
			yield return global::CoroutineManager.FireCoroutine<global::KnowledgeIsPower.SortingRoundFlow>(SortingRoundFlow_Internal(), global::CoroutineManager.GameState.kIngame);
		}
		public override void End()
		{
			if (OnRoundEnd != null)
			{
				OnRoundEnd();
			}
		}
		private global::System.Collections.IEnumerator SortingRoundFlow_Internal()
		{
			global::KnowledgeIsPower.RoundManager roundManager = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.RoundManager>.Instance;
			global::KnowledgeIsPower.SceneManager sceneManager = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.SceneManager>.Instance;
			global::KnowledgeIsPower.GameAudioManager gameAudioManager = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.GameAudioManager>.Instance;
			global::KnowledgeIsPower.AvatarManager avatarManager = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.AvatarManager>.Instance;
			if (global::KnowledgeIsPower.MultiTextTriviaQuestionSet.m_CategorySelectEnabled)
			{
				if (global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.RoundManager>.Instance.IsFirstQuestionOfGame())
				{
					yield return sceneManager.SetCurrentActiveScene(global::KnowledgeIsPower.SceneLoad.Room01, true);
					sceneManager.SetSceneActive(global::KnowledgeIsPower.SceneLoad.Trivia, true);
				}
				yield return global::CoroutineManager.FireCoroutine<global::KnowledgeIsPower.TriviaRoundFlow>(global::KnowledgeIsPower.CategorySelectFlow.CategorySelectFlow_Internal(true), global::CoroutineManager.GameState.kIngame);
			}
			gameAudioManager.StopAllMusic();
			gameAudioManager.PlayAudio("music_sorting_play"); // KIP-VERIFY: original called m_AudioManager.PlayAudio directly (inlined GameAudioManager.PlayAudio)
			gameAudioManager.PlayAudio("music_challenge_state_01"); // KIP-VERIFY: original called m_AudioManager.PlayAudio directly (inlined GameAudioManager.PlayAudio)
			global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.GameAudioManager>.Instance.MuteCharacterNoisesAndFootsteps();
			global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.Interstitial>.Instance.PrepareTitleCard(); // KIP-VERIFY: original inlined TitleCardView.Prepare + camera SetActive(true)
			global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.CameraManager>.Instance.SwitchCamera(global::KnowledgeIsPower.CameraType.Sorting);
			global::KnowledgeIsPower.ChallengeCamera cam = (global::KnowledgeIsPower.ChallengeCamera)global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.CameraManager>.Instance.GetCamera(global::KnowledgeIsPower.CameraType.Sorting);
			cam.PlayDefaultAnimation();
			yield return sceneManager.SetCurrentActiveScene(global::KnowledgeIsPower.SceneLoad.Sorting, false);
			global::UnityEngine.GameObject root = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.SceneManager>.Instance.GetSceneRoot(global::KnowledgeIsPower.SceneLoad.Sorting); // KIP-VERIFY: inlined dictionary lookup taken as GetSceneRoot
			global::KnowledgeIsPower.ChallengeScene challengeScene = root.GetComponent<global::KnowledgeIsPower.ChallengeScene>();
			avatarManager.SetAvatarPositionAndRotation(0, challengeScene.GetChamberPositionForSlot(0), (global::KnowledgeIsPower.AvatarController.AvatarIdleState)0); // KIP-VERIFY: inlined bounds-checked m_ChamberPositions[i] taken as GetChamberPositionForSlot
			avatarManager.SetAvatarPositionAndRotation(1, challengeScene.GetChamberPositionForSlot(1), (global::KnowledgeIsPower.AvatarController.AvatarIdleState)0);
			avatarManager.SetAvatarPositionAndRotation(2, challengeScene.GetChamberPositionForSlot(2), (global::KnowledgeIsPower.AvatarController.AvatarIdleState)0);
			avatarManager.SetAvatarPositionAndRotation(3, challengeScene.GetChamberPositionForSlot(3), (global::KnowledgeIsPower.AvatarController.AvatarIdleState)0);
			avatarManager.SetAvatarPositionAndRotation(4, challengeScene.GetChamberPositionForSlot(4), (global::KnowledgeIsPower.AvatarController.AvatarIdleState)0);
			avatarManager.SetAvatarPositionAndRotation(5, challengeScene.GetChamberPositionForSlot(5), (global::KnowledgeIsPower.AvatarController.AvatarIdleState)0);
			yield return global::CoroutineManager.FireCoroutine<global::KnowledgeIsPower.GameFlow>(global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.Interstitial>.Instance.RunTitleCard(), global::CoroutineManager.GameState.kIngame);
			global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.GameAudioManager>.Instance.AllowCharacterNoisesAndFootsteps();
			if (OnRoundStart != null)
			{
				OnRoundStart();
			}
			do
			{
				yield return global::CoroutineManager.FireCoroutine<global::KnowledgeIsPower.SortingRoundFlow>(global::KnowledgeIsPower.RoundIntroFlow.RoundIntroFlow_Internal(), global::CoroutineManager.GameState.kIngame);
				yield return global::CoroutineManager.FireCoroutine<global::KnowledgeIsPower.SortingRoundFlow>(global::KnowledgeIsPower.ChallengePresentQuestion.ChallengePresentQuestion_Internal(), global::CoroutineManager.GameState.kIngame);
				yield return global::CoroutineManager.FireCoroutine<global::KnowledgeIsPower.SortingRoundFlow>(global::KnowledgeIsPower.SortingPoseQuestion.SortingPoseQuestion_Internal(), global::CoroutineManager.GameState.kIngame);
				yield return global::CoroutineManager.FireCoroutine<global::KnowledgeIsPower.SortingRoundFlow>(global::KnowledgeIsPower.AllPlayersAnswered.AllPlayersAnsweredFlow_Internal(global::KnowledgeIsPower.AllPlayersAnswered.PlayersAnsweredType.kTriviaAnswer, false, false), global::CoroutineManager.GameState.kIngame);
				yield return global::CoroutineManager.FireCoroutine<global::KnowledgeIsPower.SortingRoundFlow>(global::KnowledgeIsPower.SortingScoringCalculation.SortingScoringCalculation_Internal(), global::CoroutineManager.GameState.kIngame);
				if (OnSortingQuestionAnswered != null)
				{
					OnSortingQuestionAnswered();
				}
				global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.GameAudioManager>.Instance.PlayAudio("music_challenge_state_02"); // KIP-VERIFY: original called m_AudioManager.PlayAudio directly (inlined GameAudioManager.PlayAudio)
				yield return global::CoroutineManager.FireCoroutine<global::KnowledgeIsPower.SortingRoundFlow>(global::KnowledgeIsPower.SortingRevealFlow.SortingRevealFlow_Internal(global::KnowledgeIsPower.Round.RoundType.kSorting), global::CoroutineManager.GameState.kIngame);
				if (OnQuestionOver != null)
				{
					OnQuestionOver();
				}
				global::KnowledgeIsPower.UpdateRound.UpdateRoundFlow_Internal(); // KIP-VERIFY: original inlined UpdateRoundFlow_Internal (CurrentRoundPair, UpdateRound, UpdatePlayerPositions)
				if (roundManager.NewRound || roundManager.Finished)
				{
					yield return global::CoroutineManager.FireCoroutine<global::KnowledgeIsPower.SortingRoundFlow>(global::KnowledgeIsPower.ContinuePromptFlow.ContinuePromptFlow_Internal(false, true), global::CoroutineManager.GameState.kIngame);
					break;
				}
			}
			while (true);
			gameAudioManager.IncrementTrackIndex(); // KIP-VERIFY: original inlined currentTrackIndex increment with wrap at m_triviaAudioList.Count
		}
	}
}
