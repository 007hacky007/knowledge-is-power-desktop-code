namespace KnowledgeIsPower
{
	public class FinalRoundScene : global::KnowledgeIsPower.GameScene
	{
		[global::UnityEngine.SerializeField]
		private global::KnowledgeIsPower.FinalRoundData m_data;
		[global::UnityEngine.SerializeField]
		private string m_ambienceMusicStartEvent;
		[global::UnityEngine.SerializeField]
		private string m_ambienceMusicStopEvent;
		[global::UnityEngine.SerializeField]
		private global::KnowledgeIsPower.StartingLocation m_offsceenLocator;
		[global::UnityEngine.SerializeField]
		private global::KnowledgeIsPower.StartingLocation m_startLocator;
		[global::UnityEngine.SerializeField]
		private global::KnowledgeIsPower.StartingLocation m_loserLocator;
		[global::UnityEngine.SerializeField]
		private global::FinalRoundStep[] m_steps;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform[] m_cameraLocations;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform m_winnerSpot;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform m_cameraWinnerSpot;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Animation m_Animation;
		[global::UnityEngine.SerializeField]
		private global::KnowledgeIsPower.DangerStepInfo[] m_dangerSteps;
		[global::UnityEngine.SerializeField]
		private global::AnimationVector3Curve m_cameraMoveCurve;
		[global::UnityEngine.SerializeField]
		private global::ParticlePlayground.PlaygroundParticlesC[] m_springBoardParticleSystem;
		private bool m_inDangerZone;
		private bool m_firstIterationOfDangerZone;
		private global::System.Collections.Generic.List<global::UnityEngine.AnimationState> m_animationStates;
		private global::System.Collections.Generic.Dictionary<global::KnowledgeIsPower.PowerPlay.PowerType, string> m_powerplayMap;
		private global::UnityEngine.Transform particleSystemTransform;
		public FinalRoundScene()
		{
			m_ambienceMusicStartEvent = string.Empty;
			m_ambienceMusicStopEvent = string.Empty;
			m_powerplayMap = new global::System.Collections.Generic.Dictionary<global::KnowledgeIsPower.PowerPlay.PowerType, string>(10)
			{
				{ global::KnowledgeIsPower.PowerPlay.PowerType.kBomb, "PP_Ball_BOMB_FINALE_Prefab" },
				{ global::KnowledgeIsPower.PowerPlay.PowerType.kFreeze, "PP_Ball_FREEZE_Prefab" },
				{ global::KnowledgeIsPower.PowerPlay.PowerType.kOverload, "PP_Ball_CONCEAL_Prefab" },
				{ global::KnowledgeIsPower.PowerPlay.PowerType.kPaint, "PP_Ball_PAINT_Prefab" }
			};
			m_useLightData = true;
		}

		public override void Awake()
		{
			DoBake();
			m_animationStates = new global::System.Collections.Generic.List<global::UnityEngine.AnimationState>(m_Animation.GetClipCount());
			foreach (global::UnityEngine.AnimationState item in m_Animation)
			{
				m_animationStates.Add(item);
			}
		}

		private void OnEnable()
		{
			global::KnowledgeIsPower.Singleton<global::PauseGame>.Instance.OnPause += PauseScene;
			global::KnowledgeIsPower.Singleton<global::PauseGame>.Instance.OnResume += ResumeScene;
		}

		private void OnDisable()
		{
			global::KnowledgeIsPower.Singleton<global::PauseGame>.Instance.OnPause -= PauseScene;
			global::KnowledgeIsPower.Singleton<global::PauseGame>.Instance.OnResume -= ResumeScene;
		}

		public override void SetActive(bool activate)
		{
			if (gameObject.activeInHierarchy ^ activate)
			{
				PlayAudioEvent(activate ? m_ambienceMusicStartEvent : m_ambienceMusicStopEvent); // KIP-VERIFY: original inlined PlayAudioEvent (WwiseAudioManager.Instance.PlayAudio)
			}
			base.SetActive(activate);
		}

		public void SetupSteps(global::System.Collections.Generic.List<global::KnowledgeIsPower.PowerPlayInfo> finalRoundPowerPlayOrder)
		{
			int clientCount = global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance.GetCount();
			int orderCount = finalRoundPowerPlayOrder.Count;
			for (int i = 0; i < m_steps.Length; i++)
			{
				SetupLocators(m_steps[i].EvenLocators, (clientCount & 1) == 0); // KIP-VERIFY: original read m_evenLocators directly (inlined EvenLocators)
				SetupLocators(m_steps[i].OddLocators, (clientCount & 1) != 0); // KIP-VERIFY: original read m_oddLocators directly (inlined OddLocators)
			}
			for (int j = 0; j < m_dangerSteps.Length; j++)
			{
				SetDangerZoneEnabled(false, j);
			}
			int dangerStep = 0;
			for (int k = 0; k < orderCount; k++)
			{
				m_steps[k + 1].IsDangerStep = orderCount - 1 - k < clientCount; // KIP-VERIFY: steps indexed k + 1 in the binary (step 0 is the start step)
				finalRoundPowerPlayOrder[k].PowerPlayTarget = global::KnowledgeIsPower.PowerPlay.PowerTarget.kOthers;
				if (m_steps[k + 1].IsDangerStep)
				{
					finalRoundPowerPlayOrder[k].PowerPlayTarget = global::KnowledgeIsPower.PowerPlay.PowerTarget.kAllOthers;
					if (dangerStep < m_dangerSteps.Length)
					{
						SetDangerZoneEnabled(true, dangerStep);
						dangerStep++;
					}
				}
			}
		}

		public global::System.Collections.IEnumerator ResetScene()
		{
			m_inDangerZone = false;
			m_firstIterationOfDangerZone = false;
			for (int i = 0; i < m_animationStates.Count; i++)
			{
				m_animationStates[i].speed = 1f;
			}
			PlayAnimation("RESET");
			yield return null;
			global::UnityEngine.AnimationState idle = m_Animation["FinalRound_Idle"];
			idle.wrapMode = global::UnityEngine.WrapMode.Loop;
			idle.blendMode = global::UnityEngine.AnimationBlendMode.Blend;
			idle.speed = 1f;
			idle.layer = 1;
			PlayAnimation(idle.name);
			for (int j = 0; j < m_steps.Length; j++)
			{
				m_steps[j].ResetStep(); // KIP-VERIFY: original inlined FinalRoundStep.ResetStep (ResetSprings on even and odd locators)
			}
		}

		public void LineupAvatars()
		{
			global::KnowledgeIsPower.AvatarManager avatarManager = Singleton<AvatarManager>.Instance;
			global::Wish.PG.Clients clients = global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance;
			int count = clients.GetCount();
			for (int i = 0; i < count; i++)
			{
				global::Wish.PG.Client nthClient = clients.GetNthClient(i);
				global::KnowledgeIsPower.KIPClient kIPClient = global::KnowledgeIsPower.Clients_KIPExtensionMethods.GetKIPClient(clients, nthClient.UID);
				global::KnowledgeIsPower.AvatarController avatarController = avatarManager.GetAvatarController(kIPClient.AvatarID); // KIP-VERIFY: original called private AvatarManager.GetAvatar and read m_Controller (inlined GetAvatarController)
				avatarController.transform.SetParent(m_offsceenLocator.GetTransformForSlot(avatarController.SlotId - 1), false);
				avatarController.transform.localPosition = new global::UnityEngine.Vector3(0f, 0f, 0f);
				avatarController.transform.localRotation = new global::UnityEngine.Quaternion(0f, 0f, 0f, 1f);
			}
		}

		public global::System.Collections.IEnumerator RunIntroFlow(global::System.Collections.Generic.List<global::KnowledgeIsPower.FinalRoundScore> scoreOrder)
		{
			global::Wish.PG.Clients clients = global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance;
			int totalPlayers = clients.GetCount();
			global::KnowledgeIsPower.AvatarManager avatarManager = Singleton<AvatarManager>.Instance;
			global::System.Collections.IEnumerator[] waitForRuns = new global::System.Collections.IEnumerator[totalPlayers + 1];
			waitForRuns[0] = PlayAndWaitForAnimation("ToPIPs");
			Singleton<CommentaryManager>.Instance.SetNextCommentaryPhaseAndStartComment(CommentaryManager.CommentPhase.FinaleIntro); // KIP-VERIFY: original called SetNextSpeechCommentaryPhase then SelectAndPlayComment if Enabled (inlined wrapper)
			yield return global::CoroutineManager.FireCoroutine<global::KnowledgeIsPower.TriviaRevealFlow>(Singleton<CommentaryManager>.Instance.WaitForSpeechToFinishOrTimeout(), global::CoroutineManager.GameState.kIngame);
			for (int i = 0; i < totalPlayers; i++)
			{
				global::KnowledgeIsPower.KIPClient kIPClient = global::KnowledgeIsPower.Clients_KIPExtensionMethods.GetKIPClient(clients, clients.GetNthClient(i).UID);
				global::KnowledgeIsPower.AvatarController avatarController = avatarManager.GetAvatarController(kIPClient.AvatarID); // KIP-VERIFY: original called private AvatarManager.GetAvatar and read m_Controller (inlined GetAvatarController)
				global::UnityEngine.Transform transformForSlot = m_startLocator.GetTransformForSlot(avatarController.SlotId - 1);
				waitForRuns[i + 1] = avatarController.Run(avatarController.transform.position, transformForSlot.transform.position, transformForSlot.transform.rotation, 4.5f, 0f, global::KnowledgeIsPower.AvatarController.AvatarIdleState.Passive);
			}
			yield return global::CoroutineManager.FireCoroutine<global::KnowledgeIsPower.FinalRoundScene>(global::Wish.Parallels.WaitForAll(waitForRuns), global::CoroutineManager.GameState.kIngame);
			waitForRuns[0] = PlayAndWaitForAnimation("ToSprings");
			for (int j = 0; j < totalPlayers; j++)
			{
				global::KnowledgeIsPower.KIPClient kIPClient2 = global::KnowledgeIsPower.Clients_KIPExtensionMethods.GetKIPClient(clients, clients.GetNthClient(j).UID);
				global::KnowledgeIsPower.AvatarController avatarController2 = avatarManager.GetAvatarController(kIPClient2.AvatarID); // KIP-VERIFY: original called private AvatarManager.GetAvatar and read m_Controller (inlined GetAvatarController)
				global::UnityEngine.Transform avatarLocator = m_steps[0].GetStepBySlotId(avatarController2.SlotId - 1).AvatarLocator; // KIP-VERIFY: original called private FinalRoundStep.GetTransformForSlot and read m_avatarLocator (inlined GetStepBySlotId/AvatarLocator)
				waitForRuns[j + 1] = avatarController2.Run(avatarController2.transform.position, avatarLocator.transform.position, avatarLocator.transform.rotation, 4.5f, 0f, global::KnowledgeIsPower.AvatarController.AvatarIdleState.Passive);
			}
			Singleton<PlayerPipManager>.Instance.ToggleAllPiPs(true);
			Singleton<CommentaryManager>.Instance.SetNextCommentaryPhaseAndStartComment(CommentaryManager.CommentPhase.FinaleStartingLead); // KIP-VERIFY: original called SetNextSpeechCommentaryPhase then SelectAndPlayComment if Enabled (inlined wrapper)
			yield return global::CoroutineManager.FireCoroutine<global::KnowledgeIsPower.TriviaRevealFlow>(Singleton<CommentaryManager>.Instance.WaitForSpeechToFinishOrTimeout(), global::CoroutineManager.GameState.kIngame);
			yield return global::CoroutineManager.FireCoroutine<global::KnowledgeIsPower.FinalRoundScene>(global::Wish.Parallels.WaitForAll(waitForRuns), global::CoroutineManager.GameState.kIngame);
			yield return global::CoroutineManager.FireCoroutine<global::KnowledgeIsPower.FinalRoundScene>(PipStuff(scoreOrder, 5f), global::CoroutineManager.GameState.kIngame);
			yield return global::CoroutineManager.FireCoroutine<global::KnowledgeIsPower.FinalRoundScene>(PlayAndWaitForAnimation("ToStart"), global::CoroutineManager.GameState.kIngame);
			global::KnowledgeIsPower.FinalRoundReveal.ReparentAvatars(scoreOrder);
		}

		public global::System.Collections.IEnumerator MoveCamera(int step)
		{
			step = global::UnityEngine.Mathf.Min(step, m_cameraLocations.Length - 1); // KIP-FIX: the top step has no camera of its own; the original fails when both players reach it in one round
			global::UnityEngine.Transform cameraLoc = m_cameraLocations[step];
			yield return global::CoroutineManager.FireCoroutine<global::KnowledgeIsPower.FinalRoundScene>(MoveCamera(cameraLoc.position, cameraLoc.rotation), global::CoroutineManager.GameState.kIngame);
		}

		public void InDangerZone()
		{
			if (!m_inDangerZone)
			{
				PlayAnimation("DangerZone_State"); // KIP-VERIFY: original inlined PlayAnimation (toggle Animation.enabled then Play)
				m_inDangerZone = true;
				m_firstIterationOfDangerZone = true;
			}
			else
			{
				m_firstIterationOfDangerZone = false;
			}
		}

		public global::System.Collections.IEnumerator Winner(global::System.Collections.Generic.List<global::KnowledgeIsPower.FinalRoundScore> scoreOrder)
		{
			global::KnowledgeIsPower.AvatarManager avatarManager = Singleton<AvatarManager>.Instance;
			for (int i = 0; i < scoreOrder.Count; i++)
			{
				if (scoreOrder[i].SlotId >= 0 && scoreOrder[i].Step == m_steps.Length - 1)
				{
					global::KnowledgeIsPower.AvatarController avatarController = avatarManager.GetAvatarController(scoreOrder[i].AvatarId); // KIP-VERIFY: original called private AvatarManager.GetAvatar and read m_Controller (inlined GetAvatarController)
					avatarController.transform.SetParent(m_loserLocator.GetTransformForSlot(avatarController.SlotId - 1), true);
				}
			}
			global::UnityEngine.AnimationState anim = m_Animation["WinnerFlags"];
			anim.wrapMode = global::UnityEngine.WrapMode.Once;
			anim.speed = 1f;
			anim.layer = 2;
			PlayAnimation(anim.name);
			yield return global::CoroutineManager.FireCoroutine<global::KnowledgeIsPower.FinalRoundScene>(global::Wish.Parallels.WaitForAll(new global::System.Collections.IEnumerator[2]
			{
				PlayWinnerTop(m_cameraWinnerSpot.position),
				MoveCamera(m_cameraWinnerSpot.position, m_cameraWinnerSpot.rotation)
			}), global::CoroutineManager.GameState.kIngame);
		}

		private global::System.Collections.IEnumerator MoveCamera(global::UnityEngine.Vector3 position, global::UnityEngine.Quaternion rotation)
		{
			global::UnityEngine.Transform cam = Singleton<CameraManager>.Instance.GetCamera(CameraType.Finale).Camera.transform; // KIP-VERIFY: original read CameraManager.m_cameras[Finale].m_camera directly (inlined GetCamera/Camera)
			float distance = global::UnityEngine.Vector3.Distance(cam.transform.position, position);
			if (distance >= 0.001f)
			{
				float time = global::UnityEngine.Mathf.Pow(distance, 0.3f); // KIP-VERIFY: callee is an imported two-float function (PLT thunk 0x10ae) called with (distance, 0.3f), assumed powf
				yield return global::CoroutineManager.FireCoroutine<global::KnowledgeIsPower.FinalRoundScene>(global::TransformExtensions.Move(cam.transform, cam.position, cam.rotation, position, rotation, m_cameraMoveCurve, time, true), global::CoroutineManager.GameState.kIngame);
			}
		}

		private global::System.Collections.IEnumerator PlayWinnerTop(global::UnityEngine.Vector3 position)
		{
			global::UnityEngine.Transform cam = Singleton<CameraManager>.Instance.GetCamera(CameraType.Finale).Camera.transform; // KIP-VERIFY: original read CameraManager.m_cameras[Finale].m_camera directly (inlined GetCamera/Camera)
			float distance = global::UnityEngine.Vector3.Distance(cam.transform.position, position);
			float time = global::UnityEngine.Mathf.Pow(distance, 0.3f); // KIP-VERIFY: callee is an imported two-float function (PLT thunk 0x10ae) called with (distance, 0.3f), assumed powf
			float nTime = 0f;
			float rTime = 0f;
			global::UnityEngine.AnimationState animState = m_Animation["WinnerTop"];
			PlayAnimation(animState.name);
			animState.normalizedTime = 0f;
			while (nTime < 1f)
			{
				yield return null;
				rTime += global::UnityEngine.Time.deltaTime;
				nTime = m_cameraMoveCurve.X.Evaluate((time != 0f) ? global::UnityEngine.Mathf.Clamp01(rTime / time) : 0f); // KIP-VERIFY: original inlined Mathf.Clamp01 of rTime / time (0 when time == 0)
				animState.normalizedTime = nTime;
			}
		}

		private void SetDangerZoneEnabled(bool on, int dangerStep)
		{
			if (m_dangerSteps[dangerStep].DangerStepObject != null) // KIP-VERIFY: original read m_dangerStepObject directly (inlined DangerStepObject)
			{
				m_dangerSteps[dangerStep].DangerStepObject.SetActive(on);
			}
			if (m_dangerSteps[dangerStep].NonDangerStepObject != null) // KIP-VERIFY: original read m_nonDangerStepObject directly (inlined NonDangerStepObject)
			{
				m_dangerSteps[dangerStep].NonDangerStepObject.SetActive(!on);
			}
			if (m_dangerSteps[dangerStep].Facade != null) // KIP-VERIFY: original read m_facade directly (inlined Facade)
			{
				m_dangerSteps[dangerStep].Facade.SetActive(!on);
			}
		}

		private global::System.Collections.IEnumerator PipStuff(global::System.Collections.Generic.List<global::KnowledgeIsPower.FinalRoundScore> scoreOrder, float maxLength)
		{
			int maxScore = 1;
			yield return global::KnowledgeIsPower.Singleton<global::WishWait>.Instance.WaitForSeconds(1f);
			Singleton<CommentaryManager>.Instance.SetNextCommentaryPhaseAndStartComment(CommentaryManager.CommentPhase.FinaleStartingPointConversion); // KIP-VERIFY: original called SetNextSpeechCommentaryPhase then SelectAndPlayComment if Enabled (inlined wrapper)
			yield return global::CoroutineManager.FireCoroutine<global::KnowledgeIsPower.FinalRoundPresentQuestion>(FlowBase.WaitForSpeechToFinishOrTimeout(), global::CoroutineManager.GameState.kIngame);
			global::System.Collections.IEnumerator[] playerDurations = new global::System.Collections.IEnumerator[scoreOrder.Count];
			for (int i = 0; i < scoreOrder.Count; i++)
			{
				if (scoreOrder[i].SlotId >= 0)
				{
					int scoreForPlayer = Singleton<KIPPlayerManager>.Instance.GetScoreForPlayer(scoreOrder[i].PlayerId, KIPClient.Score.ScoreType.kGameScore);
					if (maxScore < scoreForPlayer)
					{
						maxScore = scoreForPlayer;
					}
				}
			}
			Singleton<GameAudioManager>.Instance.PlayAudio("ui_finale_score_drain_play", 0f); // KIP-VERIFY: original inlined GameAudioManager.PlayAudio (null-checked m_AudioManager)
			for (int j = 0; j < scoreOrder.Count; j++)
			{
				global::KnowledgeIsPower.FinalRoundScore score = scoreOrder[j];
				if (score.SlotId >= 0)
				{
					int gameScore = Singleton<KIPPlayerManager>.Instance.GetScoreForPlayer(score.PlayerId, KIPClient.Score.ScoreType.kGameScore);
					playerDurations[j] = NumberSpinDown(score, gameScore, score.PlayerId, score.SlotId, (float)gameScore / (float)maxScore * maxLength);
				}
			}
			yield return global::CoroutineManager.FireCoroutine<global::KnowledgeIsPower.FinalRoundScene>(global::Wish.Parallels.WaitForAll(playerDurations), global::CoroutineManager.GameState.kIngame);
			Singleton<GameAudioManager>.Instance.PlayAudio("ui_finale_score_drain_stop", 0f); // KIP-VERIFY: original inlined GameAudioManager.PlayAudio (null-checked m_AudioManager)
			Singleton<PlayerPipManager>.Instance.ToggleAllPiPs(false);
		}

		private global::System.Collections.IEnumerator JumpAvatar(global::KnowledgeIsPower.FinalRoundScore score)
		{
			global::KnowledgeIsPower.AvatarController avatar = Singleton<AvatarManager>.Instance.GetAvatarController(score.AvatarId); // KIP-VERIFY: original called private AvatarManager.GetAvatar and read m_Controller (inlined GetAvatarController)
			global::FinalRoundStep prevStep = m_steps[score.PreviousStep];
			global::FinalRoundSpring prevSpring = prevStep.GetStepBySlotId(avatar.SlotId - 1); // KIP-VERIFY: original called private FinalRoundStep.GetTransformForSlot (public wrapper GetStepBySlotId)
			global::UnityEngine.Transform prevLocator = prevSpring.AvatarLocator; // KIP-VERIFY: original read m_avatarLocator directly (inlined AvatarLocator)
			global::FinalRoundStep step = m_steps[score.Step];
			global::UnityEngine.Transform locator = step.GetStepBySlotId(avatar.SlotId - 1).AvatarLocator; // KIP-VERIFY: original called private FinalRoundStep.GetTransformForSlot and read m_avatarLocator
			yield return global::KnowledgeIsPower.FinalRoundReveal.JumpAvatar(avatar, prevSpring, prevLocator.InverseTransformPoint(locator.position), score.Step);
		}

		private global::System.Collections.IEnumerator NumberSpinDown(global::KnowledgeIsPower.FinalRoundScore score, int playerScore, string uid, int slot, float duration)
		{
			global::KnowledgeIsPower.Label_Spacer ls = global::KnowledgeIsPower.Label_Spacer.GetLabelSpacer(uid);
			yield return ls.NumberSpinDown(uid, duration, playerScore, null); // KIP-VERIFY: p_uid is not captured by the callee iterator, so uid is an assumption
			Singleton<PlayerPipManager>.Instance.UpdatePlayerScore(slot, "0");
			yield return JumpAvatar(score);
		}

		public global::System.Collections.IEnumerator RunWinnerFlow(string winnerUid)
		{
			string avatarId = global::KnowledgeIsPower.Clients_KIPExtensionMethods.GetKIPClient(global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance, winnerUid).AvatarID;
			global::KnowledgeIsPower.AvatarController winner = Singleton<AvatarManager>.Instance.GetAvatarController(avatarId); // KIP-VERIFY: original called private AvatarManager.GetAvatar and read m_Controller (inlined GetAvatarController)
			winner.transform.SetParent(m_winnerSpot, false);
			winner.transform.localPosition = new global::UnityEngine.Vector3(0f, 0f, 0f);
			winner.transform.localScale = new global::UnityEngine.Vector3(1f, 1f, 1f);
			Singleton<CommentaryManager>.Instance.SetNextCommentaryPhaseAndStartComment(CommentaryManager.CommentPhase.EndingIntro); // KIP-VERIFY: original called SetNextSpeechCommentaryPhase then SelectAndPlayComment if Enabled (inlined wrapper)
			Singleton<GameAudioManager>.Instance.PlayAudio("sfx_finale_lift_start_play", 0f); // KIP-VERIFY: original inlined GameAudioManager.PlayAudio (null-checked m_AudioManager)
			yield return global::CoroutineManager.FireCoroutine<global::KnowledgeIsPower.FinalRoundScene>(PlayAndWaitForAnimation("WinnerUP"), global::CoroutineManager.GameState.kIngame);
		}

		private void PlayAnimation(string anim)
		{
			m_Animation.enabled = false;
			m_Animation.enabled = true;
			m_Animation.Play(anim, global::UnityEngine.PlayMode.StopSameLayer);
		}

		private global::System.Collections.IEnumerator PlayAndWaitForAnimation(string anim)
		{
			global::UnityEngine.AnimationState animState = m_Animation[anim];
			float time = animState.length;
			PlayAnimation(anim); // KIP-VERIFY: original inlined PlayAnimation
			while (time > 0f)
			{
				yield return null;
				time -= global::UnityEngine.Time.deltaTime;
			}
		}

		private static void SetupLocators(global::System.Collections.Generic.IList<global::FinalRoundSpring> springs, bool shouldShow)
		{
			int count = global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance.GetCount();
			int num = (count - 1) / 2 * 2; // KIP-VERIFY: decompiled as ((count - 1) - ((count - 1) >> 31)) & ~1
			if (!shouldShow)
			{
				for (int i = 0; i < springs.Count; i++)
				{
					springs[i].Hide(false);
				}
				return;
			}
			for (int j = 0; j < springs.Count; j++)
			{
				global::FinalRoundSpring finalRoundSpring = springs[j];
				if (1 - count / 2 + count + (count - 1 - num) < j || j < count + 1 - (count / 2 + num))
				{
					finalRoundSpring.Hide(false);
				}
				else
				{
					finalRoundSpring.Show();
				}
			}
		}

		private static void PlayAudioEvent(string audioEvent)
		{
			Singleton<WwiseAudioManager>.Instance.PlayAudio(audioEvent);
		}

		private void PauseScene()
		{
			for (int i = 0; i < m_animationStates.Count; i++)
			{
				m_animationStates[i].speed = 0f;
			}
		}

		private void ResumeScene()
		{
			for (int i = 0; i < m_animationStates.Count; i++)
			{
				m_animationStates[i].speed = 1f;
			}
		}

		private void PauseAnimator(bool pause)
		{
			float speed = pause ? 0f : 1f;
			for (int i = 0; i < m_animationStates.Count; i++)
			{
				m_animationStates[i].speed = speed;
			}
		}

		public void SetDoFForPowerPlay()
		{
			PlayAnimation("PowerPlayCam_RESET"); // KIP-VERIFY: original inlined PlayAnimation
		}

		public void SetDoFForQuestionPhase()
		{
			PlayAnimation("Front_RESET"); // KIP-VERIFY: original inlined PlayAnimation
		}

		public void DoBake()
		{
			global::UnityEngine.GameObject gameObject = global::UnityEngine.GameObject.Find("PP_Springs");
			global::KnowledgeIsPower.PowerPlayInfo[] powerplayInfo = m_data.PowerplayInfo; // KIP-VERIFY: original read m_data.m_powerPlayInfo directly (inlined PowerplayInfo)
			if (gameObject != null)
			{
				foreach (global::UnityEngine.Transform item in gameObject.transform)
				{
					foreach (global::UnityEngine.Transform item2 in item.Find("PP_Holder/Bone001/Bone002/Bone003/Bone004/Bone005/PP_Locator/PP_Object"))
					{
						global::UnityEngine.Object.DestroyImmediate(item2.gameObject);
					}
				}
				if (m_steps.Length > 1)
				{
					int num = 0;
					do
					{
						string text = "PP_Holder_Left_Step_" + (num + 1);
						string text2 = "PP_Holder_Right_Step_" + (num + 1);
						global::UnityEngine.Transform parent = gameObject.transform.Find(text + "/PP_Holder/Bone001/Bone002/Bone003/Bone004/Bone005/PP_Locator/PP_Object");
						global::UnityEngine.Transform parent2 = gameObject.transform.Find(text2 + "/PP_Holder/Bone001/Bone002/Bone003/Bone004/Bone005/PP_Locator/PP_Object");
						global::UnityEngine.GameObject original = global::UnityEngine.Resources.Load(m_powerplayMap[powerplayInfo[num].PowerPlay]) as global::UnityEngine.GameObject;
						CreatePowerplayIcon(original, parent);
						CreatePowerplayIcon(original, parent2);
						num++;
					}
					while (num < m_steps.Length - 1);
				}
				return;
			}
			throw new global::System.NullReferenceException("Missing PP_Springs in Final_Round!");
		}

		private static void CreatePowerplayIcon(global::UnityEngine.Object original, global::UnityEngine.Transform parent)
		{
			global::UnityEngine.GameObject gameObject = global::UnityEngine.Object.Instantiate(original) as global::UnityEngine.GameObject;
			gameObject.transform.SetParent(parent, false);
			gameObject.SetActive(true);
			global::UnityEngine.Animation componentInChildren = gameObject.GetComponentInChildren<global::UnityEngine.Animation>();
			global::UnityEngine.Animator componentInChildren2 = gameObject.GetComponentInChildren<global::UnityEngine.Animator>();
			if (componentInChildren != null)
			{
				componentInChildren.enabled = false;
			}
			if (componentInChildren2 != null)
			{
				componentInChildren2.enabled = false;
			}
		}

		public void PlaySpringBoardParticleEffect(global::UnityEngine.Vector3 p_worldPosition)
		{
			if (m_springBoardParticleSystem.Length == 0)
			{
				return;
			}
			if (particleSystemTransform == null)
			{
				particleSystemTransform = m_springBoardParticleSystem[0].transform.parent;
			}
			particleSystemTransform.position = p_worldPosition;
			for (int i = 0; i < m_springBoardParticleSystem.Length; i++)
			{
				if (m_springBoardParticleSystem[i].Initialized() && !m_springBoardParticleSystem[i].IsPrewarming()) // KIP-VERIFY: original read private initialized/isPrewarming fields directly (inlined Initialized/IsPrewarming)
				{
					for (int j = 0; j < 10; j++)
					{
						global::UnityEngine.Color color = m_springBoardParticleSystem[i].lifetimeColor.Evaluate(global::UnityEngine.Random.Range(0f, 1f));
						float x = global::UnityEngine.Random.Range(m_springBoardParticleSystem[i].initialVelocityMin.x, m_springBoardParticleSystem[i].initialVelocityMax.x);
						float y = global::UnityEngine.Random.Range(m_springBoardParticleSystem[i].initialVelocityMin.y, m_springBoardParticleSystem[i].initialVelocityMax.y);
						float z = global::UnityEngine.Random.Range(m_springBoardParticleSystem[i].initialVelocityMin.z, m_springBoardParticleSystem[i].initialVelocityMax.z);
						m_springBoardParticleSystem[i].Emit(p_worldPosition, new global::UnityEngine.Vector3(x, y, z), color); // KIP-VERIFY: original set source = Script and called private EmitProcedure (inlined public Emit(position, velocity, Color32))
					}
				}
			}
		}

		public global::KnowledgeIsPower.FinalRoundData Data { get { return m_data; } }
		public global::FinalRoundStep[] Steps { get { return m_steps; } }
		public global::UnityEngine.Transform WinnerSpot { get { return m_winnerSpot; } }
		public bool FirstIterationOfDangerZone { get { return m_firstIterationOfDangerZone; } }
	}
}
