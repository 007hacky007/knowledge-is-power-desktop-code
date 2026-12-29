namespace KnowledgeIsPower
{
	public class LinkingPoseQuestion : global::KnowledgeIsPower.FlowBase
	{
		private static global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::KnowledgeIsPower.LinkingPoseQuestion.LinkingPair>> s_OrderList = new global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::KnowledgeIsPower.LinkingPoseQuestion.LinkingPair>>();
		public LinkingPoseQuestion() { }

		private static void InitialiseOrder()
		{
			if (s_OrderList.Count == 0)
			{
				global::System.Collections.Generic.List<global::KnowledgeIsPower.LinkingPoseQuestion.LinkingPair> list1 = new global::System.Collections.Generic.List<global::KnowledgeIsPower.LinkingPoseQuestion.LinkingPair>();
				list1.Add(new global::KnowledgeIsPower.LinkingPoseQuestion.LinkingPair(1, true, 1));
				list1.Add(new global::KnowledgeIsPower.LinkingPoseQuestion.LinkingPair(1, false, 0));
				list1.Add(new global::KnowledgeIsPower.LinkingPoseQuestion.LinkingPair(2, true, 4));
				list1.Add(new global::KnowledgeIsPower.LinkingPoseQuestion.LinkingPair(3, false, 10));
				list1.Add(new global::KnowledgeIsPower.LinkingPoseQuestion.LinkingPair(2, false, 2));
				list1.Add(new global::KnowledgeIsPower.LinkingPoseQuestion.LinkingPair(4, false, 8));
				list1.Add(new global::KnowledgeIsPower.LinkingPoseQuestion.LinkingPair(5, true, 7));
				list1.Add(new global::KnowledgeIsPower.LinkingPoseQuestion.LinkingPair(5, false, 6));
				list1.Add(new global::KnowledgeIsPower.LinkingPoseQuestion.LinkingPair(4, true, 5));
				list1.Add(new global::KnowledgeIsPower.LinkingPoseQuestion.LinkingPair(6, true, 11));
				list1.Add(new global::KnowledgeIsPower.LinkingPoseQuestion.LinkingPair(3, true, 3));
				list1.Add(new global::KnowledgeIsPower.LinkingPoseQuestion.LinkingPair(6, false, 9));
				list1.Add(new global::KnowledgeIsPower.LinkingPoseQuestion.LinkingPair(7, false, 14));
				list1.Add(new global::KnowledgeIsPower.LinkingPoseQuestion.LinkingPair(8, true, 15));
				list1.Add(new global::KnowledgeIsPower.LinkingPoseQuestion.LinkingPair(7, true, 12));
				list1.Add(new global::KnowledgeIsPower.LinkingPoseQuestion.LinkingPair(8, false, 13));
				list1.Add(new global::KnowledgeIsPower.LinkingPoseQuestion.LinkingPair(9, true, 17));
				list1.Add(new global::KnowledgeIsPower.LinkingPoseQuestion.LinkingPair(9, false, 16));
				list1.Add(new global::KnowledgeIsPower.LinkingPoseQuestion.LinkingPair(10, false, 24));
				list1.Add(new global::KnowledgeIsPower.LinkingPoseQuestion.LinkingPair(11, true, 20));
				list1.Add(new global::KnowledgeIsPower.LinkingPoseQuestion.LinkingPair(11, false, 19));
				list1.Add(new global::KnowledgeIsPower.LinkingPoseQuestion.LinkingPair(12, true, 22));
				list1.Add(new global::KnowledgeIsPower.LinkingPoseQuestion.LinkingPair(12, false, 21));
				list1.Add(new global::KnowledgeIsPower.LinkingPoseQuestion.LinkingPair(13, true, 27));
				list1.Add(new global::KnowledgeIsPower.LinkingPoseQuestion.LinkingPair(10, true, 18));
				list1.Add(new global::KnowledgeIsPower.LinkingPoseQuestion.LinkingPair(14, true, 28));
				list1.Add(new global::KnowledgeIsPower.LinkingPoseQuestion.LinkingPair(15, true, 29));
				list1.Add(new global::KnowledgeIsPower.LinkingPoseQuestion.LinkingPair(13, false, 23));
				list1.Add(new global::KnowledgeIsPower.LinkingPoseQuestion.LinkingPair(14, false, 25));
				list1.Add(new global::KnowledgeIsPower.LinkingPoseQuestion.LinkingPair(15, false, 26));
				s_OrderList.Add(list1);
				global::System.Collections.Generic.List<global::KnowledgeIsPower.LinkingPoseQuestion.LinkingPair> list2 = new global::System.Collections.Generic.List<global::KnowledgeIsPower.LinkingPoseQuestion.LinkingPair>();
				list2.Add(new global::KnowledgeIsPower.LinkingPoseQuestion.LinkingPair(1, true, 1));
				list2.Add(new global::KnowledgeIsPower.LinkingPoseQuestion.LinkingPair(1, false, 0));
				list2.Add(new global::KnowledgeIsPower.LinkingPoseQuestion.LinkingPair(2, true, 4));
				list2.Add(new global::KnowledgeIsPower.LinkingPoseQuestion.LinkingPair(3, false, 10));
				list2.Add(new global::KnowledgeIsPower.LinkingPoseQuestion.LinkingPair(2, false, 2));
				list2.Add(new global::KnowledgeIsPower.LinkingPoseQuestion.LinkingPair(4, false, 8));
				list2.Add(new global::KnowledgeIsPower.LinkingPoseQuestion.LinkingPair(5, true, 7));
				list2.Add(new global::KnowledgeIsPower.LinkingPoseQuestion.LinkingPair(5, false, 6));
				list2.Add(new global::KnowledgeIsPower.LinkingPoseQuestion.LinkingPair(4, true, 5));
				list2.Add(new global::KnowledgeIsPower.LinkingPoseQuestion.LinkingPair(6, true, 11));
				list2.Add(new global::KnowledgeIsPower.LinkingPoseQuestion.LinkingPair(3, true, 3));
				list2.Add(new global::KnowledgeIsPower.LinkingPoseQuestion.LinkingPair(6, false, 9));
				list2.Add(new global::KnowledgeIsPower.LinkingPoseQuestion.LinkingPair(7, false, 14));
				list2.Add(new global::KnowledgeIsPower.LinkingPoseQuestion.LinkingPair(8, true, 15));
				list2.Add(new global::KnowledgeIsPower.LinkingPoseQuestion.LinkingPair(7, true, 12));
				list2.Add(new global::KnowledgeIsPower.LinkingPoseQuestion.LinkingPair(8, false, 13));
				list2.Add(new global::KnowledgeIsPower.LinkingPoseQuestion.LinkingPair(9, true, 17));
				list2.Add(new global::KnowledgeIsPower.LinkingPoseQuestion.LinkingPair(9, false, 16));
				list2.Add(new global::KnowledgeIsPower.LinkingPoseQuestion.LinkingPair(10, false, 24));
				list2.Add(new global::KnowledgeIsPower.LinkingPoseQuestion.LinkingPair(11, true, 20));
				list2.Add(new global::KnowledgeIsPower.LinkingPoseQuestion.LinkingPair(11, false, 19));
				list2.Add(new global::KnowledgeIsPower.LinkingPoseQuestion.LinkingPair(12, true, 22));
				list2.Add(new global::KnowledgeIsPower.LinkingPoseQuestion.LinkingPair(12, false, 21));
				list2.Add(new global::KnowledgeIsPower.LinkingPoseQuestion.LinkingPair(13, true, 27));
				list2.Add(new global::KnowledgeIsPower.LinkingPoseQuestion.LinkingPair(10, true, 18));
				list2.Add(new global::KnowledgeIsPower.LinkingPoseQuestion.LinkingPair(14, true, 28));
				list2.Add(new global::KnowledgeIsPower.LinkingPoseQuestion.LinkingPair(15, true, 29));
				list2.Add(new global::KnowledgeIsPower.LinkingPoseQuestion.LinkingPair(13, false, 23));
				list2.Add(new global::KnowledgeIsPower.LinkingPoseQuestion.LinkingPair(14, false, 25));
				list2.Add(new global::KnowledgeIsPower.LinkingPoseQuestion.LinkingPair(15, false, 26));
				s_OrderList.Add(list2);
			}
		}

		public static global::System.Collections.IEnumerator LinkingPoseQuestion_Internal()
		{
			InitialiseOrder();
			global::KnowledgeIsPower.QuestionManager questionManager = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.QuestionManager>.Instance;
			global::KnowledgeIsPower.GameAudioManager gameAudioManager = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.GameAudioManager>.Instance;
			global::KnowledgeIsPower.QuestionSet questionSet = questionManager.GetQuestionSet(global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.RoundManager>.Instance.CurrentRoundType);
			global::KnowledgeIsPower.LinkingQuestionSet.LinkingQuestion question = null;
			if (questionSet != null)
			{
				global::KnowledgeIsPower.QuestionSet.Question currentQuestion;
				questionSet.GetCurrentQuestion(out currentQuestion); // KIP-VERIFY: original read m_CurrentQuestion directly (protected field, inlined accessor)
				question = currentQuestion as global::KnowledgeIsPower.LinkingQuestionSet.LinkingQuestion;
			}
			if (OnQuestionAsked != null)
			{
				OnQuestionAsked();
			}
			global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.Interstitial>.Instance.HandBoard.SetLookAtPhoneText(global::Localisation.GetString("Question_Prompt_Linking")); // KIP-VERIFY: original set m_lookAtPhoneLabel.text directly (inlined SetLookAtPhoneText)
			global::KnowledgeIsPower.CommentaryManager.CommentPhase commentPhase = global::KnowledgeIsPower.CommentaryManager.CommentPhase.ChallengeAnswerPrompt;
			global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.CommentaryManager>.Instance.SetNextCommentaryPhaseAndStartComment(commentPhase); // KIP-VERIFY: original called SetNextSpeechCommentaryPhase then SelectAndPlayComment if enabled (inlined wrapper)
			yield return global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.Interstitial>.Instance.ShowLookAtPhone();
			gameAudioManager.PlayAudio("ui_general_answer_question_phase_play", 0f);
			yield return global::Wish.Parallels.WaitForAll(new global::System.Collections.IEnumerator[]
			{
				WaitForPostingMessages(question),
				global::KnowledgeIsPower.Singleton<global::WishWait>.Instance.WaitForSeconds(1f)
			});
			global::Wish.Core.Singleton<global::Wish.Core.PlusState>.Instance.SetShouldNotify(true); // KIP-VERIFY: original wrote bool at offset 0x64 (m_shouldNotify) directly
			s_QuestionBar.ShowQuestionBar(global::Localisation.GetString(question.m_QuestionTextID));
			yield return global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.Interstitial>.Instance.ShowTimer(true, true, 0f);
			s_DefaultTimer.StartTimer();
			global::UnityEngine.GameObject root = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.SceneManager>.Instance.GetSceneRoot(global::KnowledgeIsPower.SceneLoad.Linking);
			global::KnowledgeIsPower.ChallengeScene challengeScene = root.GetComponent<global::KnowledgeIsPower.ChallengeScene>();
			global::KnowledgeIsPower.WishCamera camInfo = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.CameraManager>.Instance.GetCamera(global::KnowledgeIsPower.CameraType.Linking); // KIP-VERIFY: original did ContainsKey/indexer on m_cameras (null if absent), assumed GetCamera
			global::KnowledgeIsPower.ChallengeCamera challengeCamera = camInfo as global::KnowledgeIsPower.ChallengeCamera;
			challengeCamera.StartRandomCameraPans();
			global::KnowledgeIsPower.SortingPoseQuestion.SetAvatarsToGrabIdle();
			challengeScene.StartActivity();
			global::TubeTokens.StartTubeTokens();
		}

		private static global::System.Collections.IEnumerator WaitForPostingMessages(global::KnowledgeIsPower.LinkingQuestionSet.LinkingQuestion question)
		{
			global::Wish.PG.PlayerManager playerManager = global::Wish.Core.Singleton<global::Wish.PG.PlayerManager>.Instance;
			global::KnowledgeIsPower.PowerPlayManager powerPlayManager = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.PowerPlayManager>.Instance;
			global::TargetClientState targetClientState = global::Wish.Core.Singleton<global::TargetClientState>.Instance;
			global::KnowledgeIsPower.RoundManager roundManager = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.RoundManager>.Instance;
			yield return SetTrackingItem(global::ReceivedItemTracker.Item.ResourcesConfirmation, false);
			yield return WaitForAllNetworkTransfers(true);
			StartTimeForPlayers(playerManager, powerPlayManager, targetClientState, roundManager, question);
			yield return WaitForAllNetworkTransfers(true);
		}

		private static void StartTimeForPlayers(global::Wish.PG.PlayerManager playerManager, global::KnowledgeIsPower.PowerPlayManager powerPlayManager, global::TargetClientState targetClientState, global::KnowledgeIsPower.RoundManager roundManager, global::KnowledgeIsPower.LinkingQuestionSet.LinkingQuestion question)
		{
			global::KipPort.PortSeed.Key("LinkingPoseQuestion.StartTimeForPlayers"); // KIP-DEBUG: -portSeed reproducible decision
			global::KnowledgeIsPower.ServerBeginLinkingAnsweringPhase message = global::Wish.Core.Singleton<global::MessageFactory>.Instance.Factory.GetMember<global::KnowledgeIsPower.ServerBeginLinkingAnsweringPhase>();
			message.QuestionID = question.m_QuestionID;
			message.QuestionText = global::Localisation.GetString(question.m_QuestionTextID);
			message.QuestionDuration = roundManager.GetRoundAnswerTime(); // KIP-VERIFY: original called private GetCurrentRound() then read m_AnswerDuration (0 if null), inlined GetRoundAnswerTime
			global::System.Collections.Generic.List<global::KnowledgeIsPower.LinkingPoseQuestion.LinkingPair> order = s_OrderList[global::UnityEngine.Random.Range(0, s_OrderList.Count)];
			for (int i = 0; i < order.Count; i++)
			{
				if (question.m_TextAnswers[0].m_Content.Count < order[i].ID)
				{
					global::UnityEngine.Debug.LogError("not enough linking answers for order ");
				}
				else if (question.m_TextAnswers[1].m_Content.Count < order[i].ID)
				{
					global::UnityEngine.Debug.LogError("not enough linking answers for order ");
				}
				else
				{
					global::KnowledgeIsPower.ServerBeginLinkingAnsweringPhase.LinkingAnswer answer = global::KnowledgeIsPower.LinkingMessages.GetLinkingMember();
					string id = ((!order[i].Side) ? question.m_TextAnswers[1].m_Content[order[i].ID - 1] : question.m_TextAnswers[0].m_Content[order[i].ID - 1]);
					answer.AnswerID = id;
					answer.DisplayText = global::Localisation.GetString(id);
					answer.MatchIndex = order[i].MatchIndex;
					answer.Direction = (global::KnowledgeIsPower.QuestionManager.ChallengeDirection)((!order[i].Side) ? 2 : 1);
					message.LinkingAnswers.Add(answer);
				}
			}
			targetClientState.SendToAllActiveClients(message); // KIP-VERIFY: original called private SendToActiveClients_IfOfflineOrHost (inlined wrapper)
			global::Wish.Core.Singleton<global::MessageFactory>.Instance.Factory.ReturnMember(message);
		}

		public static event global::System.Action OnQuestionAsked;

		private class LinkingPair : object
		{
			private int m_ID;
			private bool m_Side;
			private int m_matchIndex;
			public LinkingPair(int id, bool side, int matchIndex)
			{
				m_ID = id;
				m_Side = side;
				m_matchIndex = matchIndex;
			}
			public int ID { get { return m_ID; } }
			public bool Side { get { return m_Side; } }
			public int MatchIndex { get { return m_matchIndex; } }
		}
	}
}
