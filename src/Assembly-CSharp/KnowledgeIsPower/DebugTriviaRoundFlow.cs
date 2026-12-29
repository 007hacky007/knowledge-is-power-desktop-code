namespace KnowledgeIsPower
{
	public class DebugTriviaRoundFlow : global::KnowledgeIsPower.RoundFlow
	{
		private global::KnowledgeIsPower.MultiTextTriviaQuestionSet.CategoryNode m_StartNode;
		private bool m_EndOfRound;
		private bool m_FinishedSelectingQuestionID;
		private global::KnowledgeIsPower.QuestionSet.Question m_SelectedQuestion;
		private global::KnowledgeIsPower.Round.RoundType m_RoundTypeForActiveQuestionSet;
		private global::KnowledgeIsPower.DebugTriviaRoundFlow.RoundMode m_CurrentRoundMode;
		private global::KnowledgeIsPower.DebugTriviaRoundFlow.RoundMode m_PreviousRoundMode;
		private global::KnowledgeIsPower.DebugTriviaRoundFlow.QuestionMode m_QuestionMode;
		private global::KnowledgeIsPower.DebugInputState m_InputState;
		private bool m_OptionsEventListenersAttached;
		public DebugTriviaRoundFlow()
		{
			m_RoundTypeForActiveQuestionSet = global::KnowledgeIsPower.Round.RoundType.kInvalid;
			m_CurrentRoundMode = RoundMode.kInvalid;
			m_PreviousRoundMode = RoundMode.kInvalid;
			m_QuestionMode = QuestionMode.kInvalid;
			m_InputState = new global::KnowledgeIsPower.DebugInputState();
		}

		public override global::System.Collections.IEnumerator Run()
		{
			yield return global::CoroutineManager.FireCoroutine<DebugTriviaRoundFlow>(RunDebugTriva_Internal(), global::CoroutineManager.GameState.kIngame);
		}

		public override void End()
		{
			DetachOptionsListeners();
		}

		public global::KnowledgeIsPower.Round.RoundType GetRoundTypeForActiveQuestionSet()
		{
			return m_RoundTypeForActiveQuestionSet;
		}

		private global::System.Collections.IEnumerator RunDebugTriva_Internal()
		{
			SceneManager sceneManager = Singleton<SceneManager>.Instance;
			CameraManager cameraManager = Singleton<CameraManager>.Instance;
			ScenarioColouriser scenarioColouriser = Singleton<ScenarioColouriser>.Instance;
			GameAudioManager gameAudioManager = Singleton<GameAudioManager>.Instance;
			m_OptionsEventListenersAttached = false;
			m_RoundTypeForActiveQuestionSet = global::KnowledgeIsPower.Round.RoundType.kTrivia;
			scenarioColouriser.ResetToDefaultColours();
			UpdateGlobalTintUplighter(SceneLoad.FirstTriviaRoom);
			yield return sceneManager.SetCurrentActiveScene(SceneLoad.FirstTriviaRoom, true);
			sceneManager.SetSceneActive(SceneLoad.Trivia, true);
			NewUIDebugElements.m_DebugQuestionInfoActive = true;
			yield return null;
			gameAudioManager.StopAllMusic();
			global::CoroutineManager.FireCoroutine<GameFlow>(Singleton<global::FadeToBlack>.Instance.FromBlack(), global::CoroutineManager.GameState.kIngame);
			cameraManager.SwitchCamera(CameraType.TriviaTopDown);
			WishCamera currentCamera = cameraManager.CurrentCamera;
			if (currentCamera != null)
			{
				if (currentCamera.NodeAnimation != null)
				{
					currentCamera.NodeAnimation.Play("TopDown_RESET", global::UnityEngine.PlayMode.StopSameLayer);
				}
				if (currentCamera.CameraAnimation != null)
				{
					currentCamera.CameraAnimation.Play("TopDown_PP_RESET", global::UnityEngine.PlayMode.StopSameLayer);
				}
			}
			m_SelectedQuestion = null;
			SetRoundMode(RoundMode.kOptions);
			m_QuestionMode = QuestionMode.kAllQuestions;
			m_EndOfRound = false;
			while (!m_EndOfRound)
			{
				switch (m_CurrentRoundMode)
				{
				case RoundMode.kOptions:
					yield return global::CoroutineManager.FireCoroutine<DebugTriviaRoundFlow>(HandleOptions(), global::CoroutineManager.GameState.kIngame);
					break;
				case RoundMode.kSelectStartNode:
					yield return global::CoroutineManager.FireCoroutine<DebugTriviaRoundFlow>(SelectStartNode(), global::CoroutineManager.GameState.kIngame);
					break;
				case RoundMode.kEnterQuestionID:
					yield return global::CoroutineManager.FireCoroutine<DebugTriviaRoundFlow>(EnterQuestionID(), global::CoroutineManager.GameState.kIngame);
					break;
				case RoundMode.kBrowseQuestions:
					if (m_RoundTypeForActiveQuestionSet == global::KnowledgeIsPower.Round.RoundType.kTrivia)
					{
						yield return global::CoroutineManager.FireCoroutine<DebugTriviaRoundFlow>(BrowseQuestions(), global::CoroutineManager.GameState.kIngame);
					}
					else
					{
						yield return global::CoroutineManager.FireCoroutine<DebugTriviaRoundFlow>(BrowseChallengeQuestions(), global::CoroutineManager.GameState.kIngame);
					}
					break;
				default:
					yield break; // KIP-VERIFY: disasm 0xC0BB83 (cmpb $0x21 / ja 0xC0BC16) sends an out-of-range mode straight to the iterator return, so the loop ends without UpdateRoundFlow_Internal
				}
			}
			UpdateRound.UpdateRoundFlow_Internal();
		}

		private void SetRoundMode(global::KnowledgeIsPower.DebugTriviaRoundFlow.RoundMode roundMode)
		{
			m_PreviousRoundMode = m_CurrentRoundMode;
			m_CurrentRoundMode = roundMode;
		}

		private global::System.Collections.IEnumerator EnterQuestionID()
		{
			QuestionManager questionManager = Singleton<QuestionManager>.Instance;
			string initialText = string.Empty;
			if (m_SelectedQuestion != null)
			{
				initialText = m_SelectedQuestion.m_QuestionID;
			}
			Singleton<global::PS4IMEDialogManager>.Instance.SetPreviousMessage(initialText);
			Singleton<global::PS4IMEDialogManager>.Instance.ShowImeDialogBox("Enter Question ID", "QuestionID");
			while (Singleton<global::PS4IMEDialogManager>.Instance.GetDialogOpen())
			{
				yield return null;
			}
			string questionID = Singleton<global::PS4IMEDialogManager>.Instance.m_UserInputText;
			if (questionID == string.Empty)
			{
				m_CurrentRoundMode = RoundMode.kSelectStartNode;
			}
			else
			{
				OnQuestionIDEntered(questionID);
			}
			yield return null;
		}

		private void OnQuestionIDEntered(string questionID)
		{
			QuestionSet questionSet = Singleton<QuestionManager>.Instance.GetQuestionSet(global::KnowledgeIsPower.Round.RoundType.kDebugTrivia);
			if (questionSet != null)
			{
				QuestionSet.Question question = questionSet.FindQuestion(questionID);
				if (question != null)
				{
					m_SelectedQuestion = question;
					m_FinishedSelectingQuestionID = true;
					if (m_RoundTypeForActiveQuestionSet == global::KnowledgeIsPower.Round.RoundType.kTrivia)
					{
						MultiTextTriviaQuestionSet.MultiTextTriviaQuestion multiTextQuestion = question as MultiTextTriviaQuestionSet.MultiTextTriviaQuestion;
						if (multiTextQuestion != null)
						{
							m_StartNode = multiTextQuestion.m_CategoryNode;
						}
					}
					SetRoundMode(RoundMode.kBrowseQuestions);
				}
			}
		}

		private global::KnowledgeIsPower.QuestionSet.Question GetQuestionFromQuestionID(string questionID)
		{
			QuestionSet questionSet = Singleton<QuestionManager>.Instance.GetQuestionSet(global::KnowledgeIsPower.Round.RoundType.kDebugTrivia);
			if (questionSet == null)
			{
				return null;
			}
			return questionSet.FindQuestion(questionID);
		}

		private global::System.Collections.IEnumerator SelectStartNode()
		{
			QuestionManager questionManager = Singleton<QuestionManager>.Instance;
			MultiTextTriviaQuestionSet questionSet = questionManager.GetQuestionSet(global::KnowledgeIsPower.Round.RoundType.kDebugTrivia) as MultiTextTriviaQuestionSet;
			if (questionSet == null)
			{
				yield break;
			}
			int previouslyHighlightedCategoryNodeIndex = 0;
			MultiTextTriviaQuestionSet.CategoryNode node = questionSet.m_KnowledgeHub;
			MultiTextTriviaQuestionSet.CategoryNode startNode = m_StartNode;
			if (startNode == null)
			{
				m_StartNode = node;
				if (node == null)
				{
					yield break;
				}
			}
			else if (startNode != node)
			{
				node = startNode.m_Parent;
				for (int i = 0; i < node.m_Children.Count; i++)
				{
					if (node.m_Children[i] == startNode)
					{
						previouslyHighlightedCategoryNodeIndex = i;
						break;
					}
				}
				m_StartNode = node;
				if (node == null)
				{
					yield break;
				}
			}
			NewUIDebugElements.m_DebugKnowledgeHubViewerActive = true;
			yield return null;
			DebugKnowledgeHubViewer debugKnowledgeHubViewer = Singleton<DebugKnowledgeHubViewer>.Instance;
			if (debugKnowledgeHubViewer != null)
			{
				debugKnowledgeHubViewer.SetDisplayScreen(DebugKnowledgeHubViewer.DisplayScreen.kCategoryViewer);
				debugKnowledgeHubViewer.SetCategoryNode(m_StartNode, m_QuestionMode, previouslyHighlightedCategoryNodeIndex);
				bool finishedSelectingStartNode = false;
				while (!finishedSelectingStartNode)
				{
					m_InputState.GetInput();
					if (m_InputState.down)
					{
						debugKnowledgeHubViewer.HighlightNextCategoryNode();
					}
					if (m_InputState.up)
					{
						debugKnowledgeHubViewer.HighlightPreviousCategoryNode();
					}
					if (m_InputState.cross)
					{
						debugKnowledgeHubViewer.SelectHighlightedCategoryNode(m_QuestionMode);
					}
					if (m_InputState.circle)
					{
						debugKnowledgeHubViewer.SelectParentCategoryNode(m_QuestionMode);
					}
					if (m_InputState.triangle)
					{
						m_StartNode = debugKnowledgeHubViewer.GetHighlightedCategoryNode();
						SetRoundMode(RoundMode.kBrowseQuestions);
						finishedSelectingStartNode = true;
					}
					if (m_InputState.square || m_InputState.escape)
					{
						finishedSelectingStartNode = true;
						SetRoundMode(RoundMode.kEnterQuestionID);
					}
					if (m_InputState.pageDown)
					{
						finishedSelectingStartNode = true;
						SetRoundMode(RoundMode.kOptions);
					}
					yield return null;
				}
			}
			NewUIDebugElements.m_DebugKnowledgeHubViewerActive = false;
			yield return null;
		}

		private int CreateQuestionList(global::KnowledgeIsPower.MultiTextTriviaQuestionSet.MultiTextTriviaQuestion startQuestion, out global::System.Collections.Generic.List<global::KnowledgeIsPower.MultiTextTriviaQuestionSet.MultiTextTriviaQuestion> questionList)
		{
			if (startQuestion == null)
			{
				CreateQuestionList((MultiTextTriviaQuestionSet.CategoryNode)null, out questionList);
			}
			else
			{
				CreateQuestionList(startQuestion.m_CategoryNode, out questionList);
				for (int i = 0; i < questionList.Count; i++)
				{
					if (questionList[i].m_QuestionID == startQuestion.m_QuestionID)
					{
						return i;
					}
				}
			}
			return 0;
		}

		private int CreateQuestionList(global::KnowledgeIsPower.MultiTextTriviaQuestionSet.CategoryNode startNode, out global::System.Collections.Generic.List<global::KnowledgeIsPower.MultiTextTriviaQuestionSet.MultiTextTriviaQuestion> questionList)
		{
			QuestionManager questionManager = Singleton<QuestionManager>.Instance;
			global::System.Collections.Generic.List<MultiTextTriviaQuestionSet.MultiTextTriviaQuestion> unfilteredQuestionList = new global::System.Collections.Generic.List<MultiTextTriviaQuestionSet.MultiTextTriviaQuestion>();
			MultiTextTriviaQuestionSet questionSet = questionManager.GetQuestionSet(global::KnowledgeIsPower.Round.RoundType.kDebugTrivia) as MultiTextTriviaQuestionSet;
			if (questionSet != null)
			{
				questionSet.CreateListOfQuestionsBelowCategoryNode(startNode, ref unfilteredQuestionList, false);
			}
			global::System.Collections.Generic.List<MultiTextTriviaQuestionSet.MultiTextTriviaQuestion> filteredQuestionList;
			FilterQuestionListBasedOnQuestionMode(ref unfilteredQuestionList, out filteredQuestionList);
			questionList = filteredQuestionList;
			return 0;
		}

		private void FilterQuestionListBasedOnQuestionMode<T>(ref global::System.Collections.Generic.List<T> unfilteredQuestionList, out global::System.Collections.Generic.List<T> filteredQuestionList) where T : global::KnowledgeIsPower.QuestionSet.Question
		{
			global::System.Collections.Generic.List<string> questionPrefixList = null;
			Singleton<RoundManager>.Instance.GetQuestionPrefixListFromRoundType(m_RoundTypeForActiveQuestionSet, out questionPrefixList);
			filteredQuestionList = new global::System.Collections.Generic.List<T>();
			for (int i = 0; i < unfilteredQuestionList.Count; i++)
			{
				if (m_QuestionMode == QuestionMode.kLocalOnly)
				{
					if (unfilteredQuestionList[i].m_QuestionID.StartsWith(questionPrefixList[1]))
					{
						filteredQuestionList.Add(unfilteredQuestionList[i]);
					}
				}
				else if (m_QuestionMode == QuestionMode.kGlobalOnly)
				{
					if (unfilteredQuestionList[i].m_QuestionID.StartsWith(questionPrefixList[0]))
					{
						filteredQuestionList.Add(unfilteredQuestionList[i]);
					}
				}
				else if (m_QuestionMode == QuestionMode.kAllQuestions)
				{
					filteredQuestionList.Add(unfilteredQuestionList[i]);
				}
			}
		}

		private global::System.Collections.IEnumerator BrowseQuestions()
		{
			QuestionManager questionManager = Singleton<QuestionManager>.Instance;
			global::RandomQuestionDisplay randomQuestionDisplay = SimpleSingleton<global::RandomQuestionDisplay>.Instance;
			QuestionBar questionBar = global::UnityEngine.GameObject.Find("New UI/QuestionText").GetComponent<QuestionBar>();
			CommentaryManager commentaryManager = Singleton<CommentaryManager>.Instance;
			ScenarioColouriser scenarioColouriser = Singleton<ScenarioColouriser>.Instance;
			global::UnityEngine.GameObject triviaRoot = Singleton<SceneManager>.Instance.GetSceneRoot(SceneLoad.Trivia);
			PictureQuestionAsset pictureQuestionAsset = global::Wish.Core.ComponentLookup.FindChildComponentRecursive<PictureQuestionAsset>(triviaRoot);
			CameraManager cameraManager = Singleton<CameraManager>.Instance;
			global::System.Collections.Generic.List<MultiTextTriviaQuestionSet.MultiTextTriviaQuestion> questionList = null;
			int currentQuestionIndex = 0;
			if (m_PreviousRoundMode == RoundMode.kSelectStartNode)
			{
				CreateQuestionList(m_StartNode, out questionList);
				currentQuestionIndex = 0;
			}
			else if (m_PreviousRoundMode == RoundMode.kEnterQuestionID)
			{
				MultiTextTriviaQuestionSet.MultiTextTriviaQuestion selectedQuestion = m_SelectedQuestion as MultiTextTriviaQuestionSet.MultiTextTriviaQuestion;
				if (selectedQuestion != null)
				{
					currentQuestionIndex = CreateQuestionList(selectedQuestion, out questionList);
				}
			}
			bool finishedBrowsingQuestions = false;
			while (true)
			{
				MultiTextTriviaQuestionSet.MultiTextTriviaQuestion currentQuestion = null;
				if (questionList.Count > 0)
				{
					currentQuestion = questionList[currentQuestionIndex];
					questionManager.DEBUG_SetCurrentQuestion(currentQuestion);
					cameraManager.SwitchCamera(CameraType.TriviaTopDown);
					if (currentQuestion.m_ImageFileName != string.Empty && !currentQuestion.m_ResourcesLoaded)
					{
						Singleton<global::QuestionSerializer>.Instance.Begin(currentQuestion);
						while (Singleton<global::QuestionSerializer>.Instance.Busy)
						{
							yield return null;
						}
					}
					if (pictureQuestionAsset != null)
					{
						if (currentQuestion.m_QuestionTexture != null)
						{
							pictureQuestionAsset.TurnOnPictureAsset(currentQuestion.m_QuestionTexture, currentQuestion.m_ImageAspectRatio, true);
						}
					}
					MultiTextTriviaQuestionSet.CategoryNode categoryNode = currentQuestion.m_CategoryNode;
					while (categoryNode != null)
					{
						if (scenarioColouriser.SetBackgroundColourForCategoryNode(categoryNode))
						{
							break;
						}
						categoryNode = categoryNode.m_Parent;
					}
					questionBar.ShowQuestionBar(global::Localisation.GetString(currentQuestion.m_QuestionTextID));
					commentaryManager.SetNextCommentaryPhaseAndStartComment(CommentaryManager.CommentPhase.Question); // KIP-VERIFY: original called SetNextSpeechCommentaryPhase then SelectAndPlayComment if _Enabled (inlined SetNextCommentaryPhaseAndStartComment)
					randomQuestionDisplay.ResetRandomAnswers(4, false);
					TriviaAnswerDisplayManager.TurnOnAnswers();
					yield return Singleton<global::WishWait>.Instance.WaitForSeconds(0.5f);
				}
				while (true)
				{
					m_InputState.GetInput();
					if (m_InputState.circle)
					{
						finishedBrowsingQuestions = true;
						m_SelectedQuestion = currentQuestion;
						SetRoundMode(RoundMode.kSelectStartNode);
						break;
					}
					if (m_InputState.square || m_InputState.escape)
					{
						finishedBrowsingQuestions = true;
						m_SelectedQuestion = currentQuestion;
						SetRoundMode(RoundMode.kEnterQuestionID);
						break;
					}
					if (m_InputState.pageDown)
					{
						finishedBrowsingQuestions = true;
						SetRoundMode(RoundMode.kOptions);
						break;
					}
					if (m_InputState.left && currentQuestionIndex >= 1)
					{
						currentQuestionIndex--;
						break;
					}
					if (m_InputState.right && currentQuestionIndex < questionList.Count - 1)
					{
						currentQuestionIndex++;
						break;
					}
					if (m_InputState.down)
					{
						Singleton<CameraManager>.Instance.SwitchCamera(CameraType.TriviaTopDown);
					}
					if (m_InputState.up && currentQuestion != null)
					{
						cameraManager.SwitchCamera(CameraType.TriviaPicture);
						global::UnityEngine.Transform cameraLocator = pictureQuestionAsset.GetAssetCameraLocator(currentQuestion.m_ImageAspectRatio); // KIP-VERIFY: original read m_PortraitAssetResources/m_LandscapeAssetResources.m_CameraLocator directly (inlined GetAssetCameraLocator)
						cameraManager.CurrentCamera.Camera.transform.position = cameraLocator.position;
						cameraManager.CurrentCamera.Camera.transform.eulerAngles = cameraLocator.eulerAngles;
					}
					yield return null;
				}
				yield return null;
				if (currentQuestion != null)
				{
					if (pictureQuestionAsset != null)
					{
						if (currentQuestion.m_QuestionTexture != null)
						{
							pictureQuestionAsset.TurnOffPictureAsset(true);
							yield return Singleton<global::WishWait>.Instance.WaitForSeconds(0.5f);
						}
					}
				}
				questionBar.HideQuestionBar();
				TriviaAnswerDisplayManager.ResetTriviaAnswerBoard();
				questionManager.CleanUpAfterQuestion();
				if (finishedBrowsingQuestions)
				{
					yield break;
				}
			}
		}

		private void UpdateGlobalTintUplighter(global::KnowledgeIsPower.SceneLoad room)
		{
			global::UnityEngine.GameObject sceneRoot = Singleton<SceneManager>.Instance.GetSceneRoot(room);
			if (sceneRoot != null)
			{
				RoomScene roomScene = sceneRoot.GetComponent<RoomScene>();
				if (roomScene != null)
				{
					roomScene.UpdateGlobalTintUplighter();
				}
			}
		}

		private global::System.Collections.IEnumerator HandleOptions()
		{
			NewUIDebugElements.m_DebugKnowledgeHubViewerActive = true;
			yield return null;
			DebugKnowledgeHubViewer debugKnowledgeHubViewer = Singleton<DebugKnowledgeHubViewer>.Instance;
			if (debugKnowledgeHubViewer != null)
			{
				debugKnowledgeHubViewer.SetDisplayScreen(DebugKnowledgeHubViewer.DisplayScreen.kOptions);
				AttachOptionsListeners();
				debugKnowledgeHubViewer.SelectInitialOption();
				bool oldSimulateMouseWithTouches = global::UnityEngine.Input.simulateMouseWithTouches;
				global::UnityEngine.Input.simulateMouseWithTouches = false;
				bool finishedSelectingOptions = false;
				while (!finishedSelectingOptions)
				{
					m_InputState.GetInput();
					if (m_InputState.circle)
					{
						finishedSelectingOptions = true;
						if (m_RoundTypeForActiveQuestionSet == global::KnowledgeIsPower.Round.RoundType.kTrivia)
						{
							m_StartNode = null;
							SetRoundMode(RoundMode.kSelectStartNode);
						}
						else
						{
							SetRoundMode(RoundMode.kBrowseQuestions);
						}
					}
					yield return null;
				}
				global::UnityEngine.Input.simulateMouseWithTouches = oldSimulateMouseWithTouches;
				DetachOptionsListeners();
			}
			NewUIDebugElements.m_DebugKnowledgeHubViewerActive = false;
			yield return null;
		}

		private void AttachOptionsListeners()
		{
			if (!m_OptionsEventListenersAttached)
			{
				DebugKnowledgeHubViewer debugKnowledgeHubViewer = Singleton<DebugKnowledgeHubViewer>.Instance;
				if (debugKnowledgeHubViewer != null)
				{
					debugKnowledgeHubViewer.m_AllQuestionsEnabledListeners += OnAllQuestionsEnabled;
					debugKnowledgeHubViewer.m_GlobalQuestionsEnabledListeners += OnGlobalQuestionsEnabled;
					debugKnowledgeHubViewer.m_LocalisedQuestionsEnabledListeners += OnLocalisedQuestionsEnabled;
					debugKnowledgeHubViewer.m_TriviaRoundEnabledListeners += OnTriviaRoundEnabled;
					debugKnowledgeHubViewer.m_LinkingRoundEnabledListeners += OnLinkingRoundEnabled;
					debugKnowledgeHubViewer.m_SortingRoundEnabledListeners += OnSortingRoundEnabled;
					debugKnowledgeHubViewer.m_FinaleRoundEnabledListeners += OnFinaleRoundEnabled;
				}
				m_OptionsEventListenersAttached = true;
			}
		}

		private void DetachOptionsListeners()
		{
			if (m_OptionsEventListenersAttached)
			{
				DebugKnowledgeHubViewer debugKnowledgeHubViewer = Singleton<DebugKnowledgeHubViewer>.Instance;
				if (debugKnowledgeHubViewer != null)
				{
					debugKnowledgeHubViewer.m_AllQuestionsEnabledListeners -= OnAllQuestionsEnabled;
					debugKnowledgeHubViewer.m_GlobalQuestionsEnabledListeners -= OnGlobalQuestionsEnabled;
					debugKnowledgeHubViewer.m_LocalisedQuestionsEnabledListeners -= OnLocalisedQuestionsEnabled;
					debugKnowledgeHubViewer.m_TriviaRoundEnabledListeners -= OnTriviaRoundEnabled;
					debugKnowledgeHubViewer.m_LinkingRoundEnabledListeners -= OnLinkingRoundEnabled;
					debugKnowledgeHubViewer.m_SortingRoundEnabledListeners -= OnSortingRoundEnabled;
					debugKnowledgeHubViewer.m_FinaleRoundEnabledListeners -= OnFinaleRoundEnabled;
				}
				m_OptionsEventListenersAttached = false;
			}
		}

		private void OnAllQuestionsEnabled(bool enabled)
		{
			if (enabled)
			{
				m_QuestionMode = QuestionMode.kAllQuestions;
			}
		}

		private void OnGlobalQuestionsEnabled(bool enabled)
		{
			if (enabled)
			{
				m_QuestionMode = QuestionMode.kGlobalOnly;
			}
		}

		private void OnLocalisedQuestionsEnabled(bool enabled)
		{
			if (enabled)
			{
				m_QuestionMode = QuestionMode.kLocalOnly;
			}
		}

		private void OnTriviaRoundEnabled(bool enabled)
		{
			if (enabled)
			{
				m_RoundTypeForActiveQuestionSet = global::KnowledgeIsPower.Round.RoundType.kTrivia;
			}
		}

		private void OnLinkingRoundEnabled(bool enabled)
		{
			if (enabled)
			{
				m_RoundTypeForActiveQuestionSet = global::KnowledgeIsPower.Round.RoundType.kLinking;
			}
		}

		private void OnSortingRoundEnabled(bool enabled)
		{
			if (enabled)
			{
				m_RoundTypeForActiveQuestionSet = global::KnowledgeIsPower.Round.RoundType.kSorting;
			}
		}

		private void OnFinaleRoundEnabled(bool enabled)
		{
			if (enabled)
			{
				m_RoundTypeForActiveQuestionSet = global::KnowledgeIsPower.Round.RoundType.kFinalRound;
			}
		}

		private global::System.Collections.IEnumerator BrowseChallengeQuestions()
		{
			QuestionManager questionManager = Singleton<QuestionManager>.Instance;
			QuestionBar questionBar = global::UnityEngine.GameObject.Find("New UI/QuestionText").GetComponent<QuestionBar>();
			CommentaryManager commentaryManager = Singleton<CommentaryManager>.Instance;
			QuestionSet questionSet = questionManager.GetQuestionSet(global::KnowledgeIsPower.Round.RoundType.kDebugTrivia);
			global::System.Collections.Generic.List<QuestionSet.Question> questionList;
			questionSet.DEBUG_GetQuestionList(out questionList); // KIP-VERIFY: original read protected m_Questions directly (inlined DEBUG_GetQuestionList)
			global::System.Collections.Generic.List<QuestionSet.Question> filteredQuestionList;
			FilterQuestionListBasedOnQuestionMode(ref questionList, out filteredQuestionList);
			int currentQuestionIndex = 0;
			if (m_SelectedQuestion != null)
			{
				for (int i = 0; i < filteredQuestionList.Count; i++)
				{
					if (filteredQuestionList[i] == m_SelectedQuestion)
					{
						currentQuestionIndex = i;
						break;
					}
				}
			}
			bool finishedBrowsingQuestions = false;
			while (true)
			{
				QuestionSet.Question currentQuestion = null;
				if (filteredQuestionList.Count > 0)
				{
					currentQuestion = filteredQuestionList[currentQuestionIndex];
					questionManager.DEBUG_SetCurrentQuestion(currentQuestion);
					questionBar.ShowQuestionBar(global::Localisation.GetString(currentQuestion.m_QuestionTextID));
					commentaryManager.SetNextCommentaryPhaseAndStartComment(CommentaryManager.CommentPhase.Question); // KIP-VERIFY: original called SetNextSpeechCommentaryPhase then SelectAndPlayComment if _Enabled (inlined SetNextCommentaryPhaseAndStartComment)
					yield return Singleton<global::WishWait>.Instance.WaitForSeconds(0.5f);
				}
				while (true)
				{
					m_InputState.GetInput();
					if (m_InputState.square || m_InputState.escape)
					{
						finishedBrowsingQuestions = true;
						m_SelectedQuestion = currentQuestion;
						SetRoundMode(RoundMode.kEnterQuestionID);
						break;
					}
					if (m_InputState.pageDown)
					{
						finishedBrowsingQuestions = true;
						SetRoundMode(RoundMode.kOptions);
						break;
					}
					if (m_InputState.left && currentQuestionIndex >= 1)
					{
						currentQuestionIndex--;
						break;
					}
					if (m_InputState.right && currentQuestionIndex < filteredQuestionList.Count - 1)
					{
						currentQuestionIndex++;
						break;
					}
					yield return null;
				}
				yield return null;
				questionBar.HideQuestionBar();
				questionManager.CleanUpAfterQuestion();
				if (finishedBrowsingQuestions)
				{
					yield break;
				}
			}
		}

		private enum RoundMode : int
		{
			kInvalid = -1,
			kOptions = 0,
			kSelectStartNode = 1,
			kEnterQuestionID = 2,
			kBrowseQuestions = 3,
		}

		public enum QuestionMode : int
		{
			kInvalid = -1,
			kAllQuestions = 0,
			kGlobalOnly = 1,
			kLocalOnly = 2,
		}
	}
}
