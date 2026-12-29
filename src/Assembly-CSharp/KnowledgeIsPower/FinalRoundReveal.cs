namespace KnowledgeIsPower
{
	public class FinalRoundReveal : global::KnowledgeIsPower.FlowBase
	{
		private const float StepHeight = 0.816f;
		public const float StepDepth = 0.685f;
		public FinalRoundReveal() { }
		public static global::System.Collections.IEnumerator FinalRoundReveal_Internal(global::System.Collections.Generic.List<global::KnowledgeIsPower.FinalRoundScore> scoreOrder)
		{
			global::KnowledgeIsPower.PowerPlayResourceManager powerPlayResourceManager = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.PowerPlayResourceManager>.Instance;
			global::Wish.PG.Clients clients = global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance;
			int totalPlayers = clients.GetCount();
			global::KnowledgeIsPower.AvatarManager avatarManager = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.AvatarManager>.Instance;
			global::KnowledgeIsPower.FinalRoundScene scene = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.SceneManager>.Instance.GetScene<global::KnowledgeIsPower.FinalRoundScene>();
			global::KnowledgeIsPower.GameAudioManager gameAudioManager = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.GameAudioManager>.Instance;
			powerPlayResourceManager.ResolvePowerPlayDisplay(global::KnowledgeIsPower.PowerPlay.PowerType.kBomb);
			powerPlayResourceManager.ResolvePowerPlayDisplay(global::KnowledgeIsPower.PowerPlay.PowerType.kFreeze);
			powerPlayResourceManager.ResolvePowerPlayDisplay(global::KnowledgeIsPower.PowerPlay.PowerType.kOverload);
			powerPlayResourceManager.ResolvePowerPlayDisplay(global::KnowledgeIsPower.PowerPlay.PowerType.kPaint);
			global::KnowledgeIsPower.FlowBase.s_QuestionBar.HideQuestionBar();
			int lowestStep = int.MaxValue;
			bool onFinalStep = false;
			yield return global::KnowledgeIsPower.Singleton<global::WishWait>.Instance.WaitForSeconds(2.25f);
			global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.CommentaryManager>.Instance.SetNextCommentaryPhaseAndStartComment(global::KnowledgeIsPower.CommentaryManager.CommentPhase.FinalePoints); // KIP-VERIFY: SetNextSpeechCommentaryPhase(706) + _Enabled check + SelectAndPlayComment inlined
			int dangerZoneIterationCount = 0;
			for (int i = 0; i < scoreOrder.Count; i++)
			{
				global::KnowledgeIsPower.FinalRoundScore score = scoreOrder[i];
				if (score.SlotId >= 0)
				{
					global::KnowledgeIsPower.KIPClient kipPlayer = global::KnowledgeIsPower.Clients_KIPExtensionMethods.GetKIPClient(clients, score.PlayerId);
					global::KnowledgeIsPower.AvatarController player = avatarManager.GetAvatarController(kipPlayer.AvatarID); // KIP-VERIFY: inlined private GetAvatar + m_Controller read taken as GetAvatarController
					int stepsMoved = score.Step - score.PreviousStep;
					if (score.InDanger && dangerZoneIterationCount == 0)
					{
						scene.InDangerZone(); // KIP-VERIFY: InDangerZone body inlined
						dangerZoneIterationCount++;
					}
					if (stepsMoved != 0)
					{
						global::FinalRoundStep prevStep = scene.Steps[score.PreviousStep];
						global::FinalRoundSpring prevSpring = prevStep.GetStepBySlotId(player.SlotId - 1); // KIP-VERIFY: private GetTransformForSlot taken as public wrapper GetStepBySlotId
						global::UnityEngine.Transform target;
						if (!score.Winner)
						{
							target = scene.Steps[score.Step].GetStepBySlotId(player.SlotId - 1).AvatarLocator;
						}
						else
						{
							target = scene.WinnerSpot;
						}
						global::UnityEngine.Vector3 position = target.position;
						position = prevSpring.AvatarLocator.InverseTransformPoint(position);
						yield return global::CoroutineManager.FireCoroutine<global::KnowledgeIsPower.FinalRoundReveal>(JumpAvatar(player, prevSpring, position, stepsMoved), global::CoroutineManager.GameState.kIngame);
					}
					if (score.Step >= scene.Steps.Length - totalPlayers)
					{
						if (score.Step == scene.Steps.Length - 1)
						{
							gameAudioManager.PlayAudio("mus_finale_state_04"); // KIP-VERIFY: original called m_AudioManager.PlayAudio directly (inlined GameAudioManager.PlayAudio)
							onFinalStep = true;
						}
						else if (!onFinalStep && !score.Winner)
						{
							gameAudioManager.PlayAudio("mus_finale_state_03"); // KIP-VERIFY: original called m_AudioManager.PlayAudio directly (inlined GameAudioManager.PlayAudio)
						}
					}
					if (score.Step < lowestStep)
					{
						lowestStep = score.Step;
					}
					if (score.Winner)
					{
						gameAudioManager.PlayAudio("mus_finale_state_05"); // KIP-VERIFY: original called m_AudioManager.PlayAudio directly (inlined GameAudioManager.PlayAudio)
						global::KnowledgeIsPower.FinalRoundFlow.ScoreComparer.SortStep = true;
						scoreOrder.Sort(global::KnowledgeIsPower.FinalRoundFlow.ScoreComparer); // KIP-VERIFY: comparer argument not shown in pseudocode; assumed List.Sort(ScoreComparer) given SortStep toggle
						global::KnowledgeIsPower.FinalRoundFlow.ScoreComparer.SortStep = false;
						yield return global::CoroutineManager.FireCoroutine<global::KnowledgeIsPower.FinalRoundReveal>(scene.Winner(scoreOrder), global::CoroutineManager.GameState.kIngame);
						yield break; // KIP-VERIFY: state 3 jump-table entry (0xc15276, jtab 0x1218abc) goes straight to the epilogue, so the iterator ends after the winner
					}
				}
			}
			global::KnowledgeIsPower.FinalRoundReveal.CheckDangerZone(scoreOrder, gameAudioManager);
			yield return global::CoroutineManager.FireCoroutine<global::KnowledgeIsPower.FinalRoundPresentQuestion>(global::KnowledgeIsPower.FlowBase.WaitForSpeechToFinishOrTimeout(), global::CoroutineManager.GameState.kIngame);
			global::KnowledgeIsPower.FinalRoundReveal.ReparentAvatars(scoreOrder);
			yield return global::CoroutineManager.FireCoroutine<global::KnowledgeIsPower.FinalRoundReveal>(scene.MoveCamera(lowestStep), global::CoroutineManager.GameState.kIngame);
		}
		public static global::System.Collections.IEnumerator JumpAvatar(global::KnowledgeIsPower.AvatarController player, global::FinalRoundSpring spring, global::UnityEngine.Vector3 position, int stepsMoved)
		{
			float time = GetAnimationLength("JumpStep_" + stepsMoved, spring.JumpAnimation);
			player.transform.SetParent(spring.AvatarLocator, false);
			player.transform.localPosition = global::UnityEngine.Vector3.zero;
			player.transform.localRotation = global::UnityEngine.Quaternion.identity;
			position.y = 0f;
			spring.Jump(stepsMoved);
			player.Spring();
			global::KnowledgeIsPower.FinalRoundScene scene = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.SceneManager>.Instance.GetScene<global::KnowledgeIsPower.FinalRoundScene>();
			scene.PlaySpringBoardParticleEffect(spring.transform.position);
			yield return global::CoroutineManager.FireCoroutine<global::KnowledgeIsPower.FinalRoundReveal>(global::TransformExtensions.Move(player.transform, position, time, false), global::CoroutineManager.GameState.kIngame);
			yield return global::KnowledgeIsPower.Singleton<global::WishWait>.Instance.WaitForSeconds(global::UnityEngine.Random.Range(1.05f, 1.15f) * time);
		}
		public static void ReparentAvatars(global::System.Collections.Generic.List<global::KnowledgeIsPower.FinalRoundScore> scoreOrder)
		{
			global::KnowledgeIsPower.AvatarManager avatarManager = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.AvatarManager>.Instance;
			global::KnowledgeIsPower.FinalRoundScene scene = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.SceneManager>.Instance.GetScene<global::KnowledgeIsPower.FinalRoundScene>();
			for (int i = 0; i < scoreOrder.Count; i++)
			{
				if (scoreOrder[i].SlotId >= 0)
				{
					int step = scoreOrder[i].Step;
					global::KnowledgeIsPower.AvatarController avatarController = avatarManager.GetAvatarController(scoreOrder[i].AvatarId); // KIP-VERIFY: inlined private GetAvatar + m_Controller read taken as GetAvatarController
					global::FinalRoundSpring step2 = scene.Steps[step].GetStepBySlotId(avatarController.SlotId - 1); // KIP-VERIFY: private GetTransformForSlot taken as public wrapper GetStepBySlotId
					avatarController.transform.SetParent(step2.AvatarLocator, false);
					avatarController.transform.localPosition = global::UnityEngine.Vector3.zero;
				}
			}
		}
		private static float GetAnimationLength(string animName, global::UnityEngine.Animation animation)
		{
			global::System.Collections.IEnumerator enumerator = animation.GetEnumerator();
			while (enumerator.MoveNext())
			{
				global::UnityEngine.AnimationState animationState = enumerator.Current as global::UnityEngine.AnimationState;
				if (animationState != null && animationState.clip.name == animName)
				{
					return animationState.length;
				}
			}
			return 0f;
		}
		private static void CheckDangerZone(global::System.Collections.Generic.List<global::KnowledgeIsPower.FinalRoundScore> scoreOrder, global::KnowledgeIsPower.GameAudioManager gameAudioManager)
		{
			for (int i = 0; i < scoreOrder.Count; i++)
			{
				if (scoreOrder[i].SlotId >= 0 && scoreOrder[i].InDanger && !scoreOrder[i].Winner)
				{
					return;
				}
			}
			gameAudioManager.PlayAudio("mus_finale_state_02"); // KIP-VERIFY: original called m_AudioManager.PlayAudio directly (inlined GameAudioManager.PlayAudio)
		}
	}
}
