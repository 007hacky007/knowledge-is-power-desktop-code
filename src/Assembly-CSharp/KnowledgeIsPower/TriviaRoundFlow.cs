namespace KnowledgeIsPower
{
	public class TriviaRoundFlow : global::KnowledgeIsPower.RoundFlow
	{
		public TriviaRoundFlow() { }

		public override global::System.Collections.IEnumerator Run()
		{
			yield return global::CoroutineManager.FireCoroutine<global::KnowledgeIsPower.TriviaRoundFlow>(RunTriva_Internal(), global::CoroutineManager.GameState.kIngame);
		}

		public override void End()
		{
			if (OnRoundEnd != null)
			{
				OnRoundEnd();
			}
		}

		private global::System.Collections.IEnumerator RunTriva_Internal()
		{
			global::KnowledgeIsPower.PowerPlayManager powerPlayManager = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.PowerPlayManager>.Instance;
			global::KnowledgeIsPower.RoundManager roundManager = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.RoundManager>.Instance;
			global::KnowledgeIsPower.SceneManager sceneManager = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.SceneManager>.Instance;
			global::KnowledgeIsPower.GameAudioManager gameAudioManager = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.GameAudioManager>.Instance;
			global::KnowledgeIsPower.ScenarioColouriser scenarioColouriser = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.ScenarioColouriser>.Instance;
			if (global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.RoundManager>.Instance.CurrentIterationOfGame == 0)
			{
				if (scenarioColouriser != null)
				{
					scenarioColouriser.ResetToDefaultColours();
				}
				UpdateGlobalTintUplighter(global::KnowledgeIsPower.SceneLoad.Room01);
				yield return sceneManager.SetCurrentActiveScene(global::KnowledgeIsPower.SceneLoad.Room01, true);
				global::KnowledgeIsPower.ServerColourMessage serverColourMessage = global::Wish.Core.Singleton<global::MessageFactory>.Instance.Factory.GetMember<global::KnowledgeIsPower.ServerColourMessage>();
				serverColourMessage.BackgroundTint = scenarioColouriser.BackgroundTint; // KIP-VERIFY: original read m_CachedBackgroundTint
				serverColourMessage.PrimaryTint = scenarioColouriser.PrimaryTint; // KIP-VERIFY: original read m_CachedPrimaryTint
				serverColourMessage.SecondaryTint = scenarioColouriser.SecondaryTint; // KIP-VERIFY: original read m_CachedSecondaryTint
				serverColourMessage.Rainbow = false;
				serverColourMessage.RoundType = global::KnowledgeIsPower.Round.RoundType.kTrivia;
				global::Wish.Core.Singleton<global::TargetClientState>.Instance.SendToAllActiveClients(serverColourMessage); // KIP-VERIFY: original called private SendToActiveClients_IfOfflineOrHost (SendToAllActiveClients inlined)
				global::Wish.Core.Singleton<global::MessageFactory>.Instance.Factory.ReturnMember(serverColourMessage);
				sceneManager.SetSceneActive(global::KnowledgeIsPower.SceneLoad.Trivia, true);
			}
			if (OnRoundStart != null)
			{
				OnRoundStart();
			}
			do
			{
				bool powerPlayForIteration;
				switch (powerPlayManager.PowerPlayState)
				{
				case global::KnowledgeIsPower.PowerPlayManager.PowerPlayUsage.kOn:
					powerPlayForIteration = true;
					break;
				case global::KnowledgeIsPower.PowerPlayManager.PowerPlayUsage.kSkipFirstQuestion:
					powerPlayForIteration = roundManager.CurrentIterationOfGame != 0;
					break;
				default:
					powerPlayForIteration = false;
					break;
				}
				if (global::KnowledgeIsPower.MultiTextTriviaQuestionSet.m_CategorySelectEnabled)
				{
					yield return global::CoroutineManager.FireCoroutine<global::KnowledgeIsPower.TriviaRoundFlow>(global::KnowledgeIsPower.CategorySelectFlow.CategorySelectFlow_Internal(false), global::CoroutineManager.GameState.kIngame);
				}
				gameAudioManager.PlayTriviaMusic(global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.RoundManager>.Instance.CurrentIterationOfCurrentRound);
				gameAudioManager.PlayAudio("music_trivia_state_01"); // KIP-VERIFY: original called m_AudioManager.PlayAudio directly (inlined GameAudioManager.PlayAudio)
				int roundPlaythroughCount = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.RoundManager>.Instance.GetCurrentRoundPlaythroughsCount();
				int numTriviaRooms = 9;
				int selectedTriviaRoom = roundPlaythroughCount % numTriviaRooms;
				global::KnowledgeIsPower.SceneLoad nextTriviaRoom = global::KnowledgeIsPower.SceneLoad.FirstTriviaRoom + selectedTriviaRoom;
				global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.GameAudioManager>.Instance.MuteCharacterNoisesAndFootsteps();
				global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.Interstitial>.Instance.PrepareTitleCard(); // KIP-VERIFY: original inlined TitleCardView.Prepare + camera SetActive(true)
				sceneManager.SetCurrentActiveSceneImmediately(nextTriviaRoom);
				sceneManager.SetSceneActive(global::KnowledgeIsPower.SceneLoad.Trivia, true);
				if (powerPlayForIteration)
				{
					global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.CameraManager>.Instance.SwitchCamera(global::KnowledgeIsPower.CameraType.Powerplay);
				}
				if (scenarioColouriser != null)
				{
					global::KnowledgeIsPower.QuestionManager.CurrentChoice currentChoice = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.QuestionManager>.Instance.GetCurrentChoice(); // KIP-VERIFY: original read m_CurrentChoice directly
					if (currentChoice != null)
					{
						global::KnowledgeIsPower.MultiTextTriviaQuestionSet.MultiTextTriviaQuestion nextQuestion = currentChoice.m_NextQuestion as global::KnowledgeIsPower.MultiTextTriviaQuestionSet.MultiTextTriviaQuestion;
						if (nextQuestion != null)
						{
							scenarioColouriser.SetBackgroundColourForCategoryNode(nextQuestion.m_CategoryNode); // KIP-VERIFY: original inlined SetBackgroundColourForCategoryNode with null checks on question and node
						}
					}
				}
				UpdateGlobalTintUplighter(nextTriviaRoom);
				global::KnowledgeIsPower.TriviaAnswerDisplayManager.ResetTriviaAnswerBoard();
				if (!global::OnlineLookup.Manager.IsOnlineGameActive || global::OnlineLookup.Manager.IsHost)
				{
					global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.QuestionManager>.Instance.AdvanceToNextQuestion();
				}
				if (!powerPlayForIteration)
				{
					global::KnowledgeIsPower.QuestionSet questionSet = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.QuestionManager>.Instance.GetQuestionSet(global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.RoundManager>.Instance.CurrentRoundType);
					global::KnowledgeIsPower.MultiTextTriviaQuestionSet.MultiTextTriviaQuestion question = null;
					if (questionSet != null)
					{
						global::KnowledgeIsPower.QuestionSet.Question currentQuestion;
						questionSet.GetCurrentQuestion(out currentQuestion); // KIP-VERIFY: original read m_CurrentQuestion directly (protected field, inlined accessor)
						question = currentQuestion as global::KnowledgeIsPower.MultiTextTriviaQuestionSet.MultiTextTriviaQuestion;
					}
					global::UnityEngine.GameObject sceneRoot = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.SceneManager>.Instance.GetSceneRoot(global::KnowledgeIsPower.SceneLoad.Trivia);
					global::KnowledgeIsPower.PictureQuestionAsset pictureQuestionAsset = global::Wish.Core.ComponentLookup.FindChildComponentRecursive<global::KnowledgeIsPower.PictureQuestionAsset>(sceneRoot);
					bool pictureAsset;
					if (question.m_QuestionTexture == null && (string.Equals(question.m_ImageFileName, string.Empty) || question.m_ResourcesLoaded)) // KIP-VERIFY: branch structure recovered from goto-heavy code
					{
						pictureAsset = false;
						global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.CameraManager>.Instance.SwitchCamera(global::KnowledgeIsPower.CameraType.TriviaNoAsset);
					}
					else
					{
						global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.CameraManager>.Instance.SwitchCamera(global::KnowledgeIsPower.CameraType.TriviaPicture);
						global::UnityEngine.Transform assetCameraLocator = pictureQuestionAsset.GetAssetCameraLocator(question.m_ImageAspectRatio); // KIP-VERIFY: original inlined GetAssetCameraLocator
						global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.CameraManager>.Instance.CurrentCamera.Camera.transform.position = assetCameraLocator.position; // KIP-VERIFY: CurrentCamera/Camera accessors inlined (backing field + m_camera)
						global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.CameraManager>.Instance.CurrentCamera.Camera.transform.eulerAngles = assetCameraLocator.eulerAngles;
						pictureAsset = true;
					}
					if (pictureQuestionAsset != null)
					{
						global::Wish.PG.Clients clients = global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance;
						pictureQuestionAsset.LineUpAvatarsInQuestionFormation(clients.GetCount(), pictureAsset, question.m_ImageAspectRatio); // KIP-VERIFY: player count read from Clients m_clients list size (GetCount inlined)
					}
				}
				yield return global::CoroutineManager.FireCoroutine<global::KnowledgeIsPower.TriviaRoundFlow>(global::KnowledgeIsPower.RoundIntroFlow.RoundIntroFlow_Internal(), global::CoroutineManager.GameState.kIngame);
				yield return global::CoroutineManager.FireCoroutine<global::KnowledgeIsPower.GameFlow>(global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.Interstitial>.Instance.RunTitleCard(), global::CoroutineManager.GameState.kIngame);
				global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.GameAudioManager>.Instance.AllowCharacterNoisesAndFootsteps();
				if (powerPlayForIteration)
				{
					gameAudioManager.PlayAudio("music_trivia_state_02"); // KIP-VERIFY: original called m_AudioManager.PlayAudio directly
					yield return global::CoroutineManager.FireCoroutine<global::KnowledgeIsPower.TriviaRoundFlow>(global::KnowledgeIsPower.PowerPlaySelectionFlow.PowerPlaySelectionFlow_Internal(true), global::CoroutineManager.GameState.kIngame);
					yield return global::CoroutineManager.FireCoroutine<global::KnowledgeIsPower.TriviaRoundFlow>(global::KnowledgeIsPower.AllPlayersAnswered.AllPlayersAnsweredFlow_Internal(global::KnowledgeIsPower.AllPlayersAnswered.PlayersAnsweredType.kPowerPlay, true, false), global::CoroutineManager.GameState.kIngame);
					gameAudioManager.PlayAudio("music_trivia_state_03"); // KIP-VERIFY: original called m_AudioManager.PlayAudio directly
					yield return global::CoroutineManager.FireCoroutine<global::KnowledgeIsPower.TriviaRoundFlow>(global::KnowledgeIsPower.PowerPlaySelectionResolutionFlow.PowerPlaySelectionResolutionFlow_Internal(), global::CoroutineManager.GameState.kIngame);
					yield return global::CoroutineManager.FireCoroutine<global::KnowledgeIsPower.TriviaRoundFlow>(global::KnowledgeIsPower.PowerPlayRevealFlow.PowerPlayRevealFlow_Internal(true), global::CoroutineManager.GameState.kIngame);
				}
				yield return global::CoroutineManager.FireCoroutine<global::KnowledgeIsPower.TriviaRoundFlow>(global::KnowledgeIsPower.TriviaPresentQuestion.TriviaPresentQuestion_Internal(), global::CoroutineManager.GameState.kIngame);
				yield return global::CoroutineManager.FireCoroutine<global::KnowledgeIsPower.TriviaRoundFlow>(global::KnowledgeIsPower.TriviaPoseQuestion.TriviaPoseQuestion_Internal(), global::CoroutineManager.GameState.kIngame);
				yield return global::CoroutineManager.FireCoroutine<global::KnowledgeIsPower.TriviaRoundFlow>(global::KnowledgeIsPower.AllPlayersAnswered.AllPlayersAnsweredFlow_Internal(global::KnowledgeIsPower.AllPlayersAnswered.PlayersAnsweredType.kTriviaAnswer, false, false), global::CoroutineManager.GameState.kIngame);
				yield return global::CoroutineManager.FireCoroutine<global::KnowledgeIsPower.TriviaRoundFlow>(global::KnowledgeIsPower.TriviaScoringCalculation.TriviaScoringCalculation_Internal(), global::CoroutineManager.GameState.kIngame);
				if (OnTriviaQuestionAnswered != null)
				{
					OnTriviaQuestionAnswered();
				}
				yield return global::CoroutineManager.FireCoroutine<global::KnowledgeIsPower.TriviaRoundFlow>(global::KnowledgeIsPower.TriviaRevealFlow.TriviaRevealFlow_Internal(), global::CoroutineManager.GameState.kIngame);
				yield return global::CoroutineManager.FireCoroutine<global::KnowledgeIsPower.TriviaRoundFlow>(global::KnowledgeIsPower.TriviaScoringFlow.TriviaScoringFlow_Internal(), global::CoroutineManager.GameState.kIngame);
				yield return global::CoroutineManager.FireCoroutine<global::KnowledgeIsPower.TriviaRoundFlow>(global::KnowledgeIsPower.ContinuePromptFlow.ContinuePromptFlow_Internal(false, true), global::CoroutineManager.GameState.kIngame);
				global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.GameAudioManager>.Instance.ContinueEvent();
				global::UnityEngine.Transform pathF = global::KnowledgeIsPower.Singleton<global::PathManager>.Instance.transform;
				if (pathF != null)
				{
					pathF.localPosition = global::UnityEngine.Vector3.zero;
				}
				if (OnQuestionOver != null)
				{
					OnQuestionOver();
				}
				global::KnowledgeIsPower.TriviaAnswerDisplayManager.ResetTriviaAnswerBoard();
				global::KnowledgeIsPower.UpdateRound.UpdateRoundFlow_Internal(); // KIP-VERIFY: original inlined UpdateRoundFlow_Internal (CurrentRoundPair, UpdateRound, UpdatePlayerPositions)
			}
			while (!roundManager.NewRound && !roundManager.Finished);
		}

		private void UpdateGlobalTintUplighter(global::KnowledgeIsPower.SceneLoad room)
		{
			global::UnityEngine.GameObject sceneRoot = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.SceneManager>.Instance.GetSceneRoot(room);
			if (sceneRoot != null)
			{
				global::KnowledgeIsPower.RoomScene component = sceneRoot.GetComponent<global::KnowledgeIsPower.RoomScene>();
				if (component != null)
				{
					component.UpdateGlobalTintUplighter();
				}
			}
		}

		public static event global::System.Action OnTriviaQuestionAnswered;
		public static event global::System.Action OnQuestionOver;
		public static event global::System.Action OnRoundStart;
		public static event global::System.Action OnRoundEnd;
	}
}
