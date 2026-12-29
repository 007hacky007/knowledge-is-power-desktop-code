namespace KnowledgeIsPower
{
	public abstract class FlowBase : object
	{
		public const float s_guiTextDisplayTimeSec = 1f;
		private const float s_nonEssentialTransfersDisableTimeSec = 5f;
		protected static global::DefaultTimer s_DefaultTimer;
		protected static global::KnowledgeIsPower.QuestionBar s_QuestionBar;
		protected static global::KnowledgeIsPower.CategoryDisplay s_CurrentCategory;
		private static bool s_Initialised;
		protected FlowBase() { }

		protected static global::System.Collections.IEnumerator WaitForAnswersReceived(float timeoutSec)
		{
			yield return global::CoroutineManager.FireCoroutine<FlowBase>(WaitForAnswers(global::Wish.PG.Player.AnswerState.NoAnswerFromClient, timeoutSec), global::CoroutineManager.GameState.kIngame);
		}

		private static global::System.Collections.IEnumerator WaitForAnswers(global::Wish.PG.Player.AnswerState requiredState, float timeoutSec)
		{
			Singleton<GameFlow>.Instance.GameIsWaiting = true;
			_ = Singleton<global::WishWait>.Instance; // KIP-VERIFY: result of Instance get is unused in the original; getter call kept
			global::Wish.PG.PlayerManager playerManager = global::Wish.Core.Singleton<global::Wish.PG.PlayerManager>.Instance;
			global::TargetClientState targetClientState = global::Wish.Core.Singleton<global::TargetClientState>.Instance;
			float endTime = global::UnityEngine.Time.realtimeSinceStartup + timeoutSec;
			float showTextTime = global::UnityEngine.Time.realtimeSinceStartup + s_guiTextDisplayTimeSec;
			float nonEssentialTransfersDisableTime = global::UnityEngine.Time.realtimeSinceStartup + s_nonEssentialTransfersDisableTimeSec;
			while (true)
			{
				bool allAnswered = true;
				global::System.Collections.Generic.List<string> gamePlayerUIDs = playerManager.GetGamePlayerUIDs();
				for (int i = 0; i < gamePlayerUIDs.Count; i++)
				{
					string playerUID = gamePlayerUIDs[i];
					if (requiredState != global::Wish.PG.Player.AnswerState.NoAnswerFromClient || !global::Wish.Core.Singleton<global::TargetClientState>.Instance.GetGamePlayerIsMissing(playerUID))
					{
						global::Wish.PG.Player player = playerManager.GetPlayer(playerUID);
						int answerValue = -2;
						if (player != null)
						{
							answerValue = player.AnswerValue;
						}
						_ = global::UnityEngine.Time.realtimeSinceStartup; // KIP-VERIFY: result unused in the original binary (comparison against showTextTime apparently compiled out)
						if (answerValue <= (int)requiredState)
						{
							allAnswered = false;
							break;
						}
					}
				}
				if (!allAnswered && global::UnityEngine.Time.realtimeSinceStartup <= endTime)
				{
					_ = global::UnityEngine.Time.realtimeSinceStartup; // KIP-VERIFY: result unused in the original binary (comparison against showTextTime apparently compiled out)
					if (5f < global::UnityEngine.Time.realtimeSinceStartup) // KIP-VERIFY: binary compares against the literal 5.0, not nonEssentialTransfersDisableTime
					{
						global::PreemptiveResourceSender.SetEnableNonEssentialTransfers(false); // KIP-VERIFY: original wrote private static ms_nonEssentialTransfersEnabled (inlined setter)
					}
					yield return null;
					continue;
				}
				break;
			}
			_ = Singleton<global::WishWait>.Instance; // KIP-VERIFY: result of Instance get is unused in the original; getter call kept
			Singleton<GameFlow>.Instance.GameIsWaiting = false;
		}

		public static global::System.Collections.IEnumerator WaitForAllNetworkTransfers(bool showNetworkMessage = true)
		{
			Singleton<GameFlow>.Instance.GameIsWaiting = true;
			_ = Singleton<global::WishWait>.Instance; // KIP-VERIFY: result of Instance get is unused in the original; getter call kept
			global::ClientServerContentReceive contentReceive = global::ClientServerContentSend.Instance.gameObject.GetComponent<global::ClientServerContentReceive>();
			global::Wish.Core.IDataCommsProvider dataComms = global::ProjectNetworkHelpers.GetDataCommsProvider();
			global::ClientServerSendQueue socketDataSendQueue = global::ClientServerContentSend.Instance.gameObject.GetComponent<global::ClientServerSendQueue>();
			float showTextTime = global::UnityEngine.Time.realtimeSinceStartup + s_guiTextDisplayTimeSec;
			float nonEssentialTransfersDisableTime = global::UnityEngine.Time.realtimeSinceStartup + s_nonEssentialTransfersDisableTimeSec;
			while (true)
			{
				bool anyActiveTransfers;
				if (global::ClientServerContentSend.Instance.GetAreAnySendTransfers()) // KIP-VERIFY: original used List.Exists(ContentSendTransfer.GetIsNotCompleted) on protected m_ContentSendTransfers (inlined GetAreAnySendTransfers)
				{
					anyActiveTransfers = true;
				}
				else
				{
					anyActiveTransfers = contentReceive.GetAreAnyActiveTransfers(); // KIP-VERIFY: original used List.Exists(TransferActive) on protected m_pendingContentTransfers (inlined GetAreAnyActiveTransfers)
					if (!anyActiveTransfers)
					{
						anyActiveTransfers = dataComms.GetIsAnyActivity();
						if (!anyActiveTransfers)
						{
							anyActiveTransfers = socketDataSendQueue.GetAreAnyActiveSendsToActivePeers();
						}
					}
				}
				_ = global::Wish.Core.Singleton<global::TransferStats>.Instance; // KIP-VERIFY: result of Instance get is unused in the original; getter call kept
				if (!anyActiveTransfers)
				{
					Singleton<global::WaitingForNetworkMessage>.Instance.ClearFlag(global::WaitingForNetworkMessage.ShowReason.WaitingForClients);
					_ = Singleton<global::WishWait>.Instance; // KIP-VERIFY: result of Instance get is unused in the original; getter call kept
					Singleton<GameFlow>.Instance.GameIsWaiting = false;
					yield break;
				}
				if (showNetworkMessage)
				{
					if (showTextTime < global::UnityEngine.Time.realtimeSinceStartup)
					{
						if (!Singleton<global::WaitingForNetworkMessage>.Instance.GetIsEnabled()) // KIP-VERIFY: original tested m_showReason == 0 directly (inlined GetIsEnabled)
						{
							global::Wish.Core.Singleton<global::ServerTelemetryBehaviour>.Instance.SendUX("Network", "Info", "Waiting for Network");
						}
						Singleton<global::WaitingForNetworkMessage>.Instance.SetFlag(global::WaitingForNetworkMessage.ShowReason.WaitingForClients);
					}
				}
				if (nonEssentialTransfersDisableTime < global::UnityEngine.Time.realtimeSinceStartup)
				{
					global::PreemptiveResourceSender.SetEnableNonEssentialTransfers(false); // KIP-VERIFY: original wrote private static ms_nonEssentialTransfersEnabled (inlined setter)
				}
				yield return null;
			}
		}

		protected static global::System.Collections.IEnumerator WaitForItemForAllPlayers(global::ReceivedItemTracker.Item item, float timeout, bool showNetworkMessage = true)
		{
			Singleton<GameFlow>.Instance.GameIsWaiting = true;
			global::TransferStats.GameDelayReason delayedReason = global::TransferStats.GameDelayReason.NotADelay;
			bool received = global::Wish.Core.Singleton<global::ReceivedItemTracker>.Instance.GetHaveReceivedForAllPlayers(item);
			_ = global::Wish.Core.Singleton<global::TransferStats>.Instance; // KIP-VERIFY: result of Instance get is unused in the original (delayedReason is stored but never read); getter call kept
			float endTime = global::UnityEngine.Time.realtimeSinceStartup + timeout;
			float showTextTime = global::UnityEngine.Time.realtimeSinceStartup + s_guiTextDisplayTimeSec;
			float nonEssentialTransfersDisableTime = global::UnityEngine.Time.realtimeSinceStartup + s_nonEssentialTransfersDisableTimeSec;
			while (true)
			{
				received = global::Wish.Core.Singleton<global::ReceivedItemTracker>.Instance.GetHaveReceivedForAllPlayers(item);
				_ = global::Wish.Core.Singleton<global::TransferStats>.Instance; // KIP-VERIFY: result of Instance get is unused in the original; getter call kept
				if (!received && global::UnityEngine.Time.realtimeSinceStartup <= endTime)
				{
					if (showNetworkMessage)
					{
						if (showTextTime < global::UnityEngine.Time.realtimeSinceStartup)
						{
							if (!Singleton<global::WaitingForNetworkMessage>.Instance.GetIsEnabled()) // KIP-VERIFY: original tested m_showReason == 0 directly (inlined GetIsEnabled)
							{
								global::Wish.Core.Singleton<global::ServerTelemetryBehaviour>.Instance.SendUX("Network", "Info", "Waiting for Network");
							}
							Singleton<global::WaitingForNetworkMessage>.Instance.SetFlag(global::WaitingForNetworkMessage.ShowReason.WaitingForClients);
						}
					}
					if (nonEssentialTransfersDisableTime < global::UnityEngine.Time.realtimeSinceStartup)
					{
						global::PreemptiveResourceSender.SetEnableNonEssentialTransfers(false); // KIP-VERIFY: original wrote private static ms_nonEssentialTransfersEnabled (inlined setter)
					}
					yield return true;
					continue;
				}
				break;
			}
			_ = global::Wish.Core.Singleton<global::TransferStats>.Instance; // KIP-VERIFY: result of Instance get is unused in the original; getter call kept
			Singleton<global::WaitingForNetworkMessage>.Instance.ClearFlag(global::WaitingForNetworkMessage.ShowReason.WaitingForClients);
			Singleton<GameFlow>.Instance.GameIsWaiting = false;
		}

		protected static global::System.Collections.IEnumerator WaitForResourcesConfirmations(float resendManifestPeriodSec, bool showNetworkMessage = true)
		{
			Singleton<GameFlow>.Instance.GameIsWaiting = true;
			_ = Singleton<global::WishWait>.Instance; // KIP-VERIFY: result of Instance get is unused in the original; getter call kept
			global::ReceivedItemTracker.Item item = global::ReceivedItemTracker.Item.ResourcesConfirmation;
			global::TransferStats.GameDelayReason delayedReason = global::TransferStats.GameDelayReason.NotADelay;
			bool received = global::Wish.Core.Singleton<global::ReceivedItemTracker>.Instance.GetHaveReceivedForAllPlayers(item);
			_ = global::Wish.Core.Singleton<global::TransferStats>.Instance; // KIP-VERIFY: result of Instance get is unused in the original (delayedReason is stored but never read); getter call kept
			float endTime = global::UnityEngine.Time.realtimeSinceStartup + resendManifestPeriodSec;
			float nonEssentialTransfersDisableTime = global::UnityEngine.Time.realtimeSinceStartup + s_nonEssentialTransfersDisableTimeSec;
			while (true)
			{
				received = global::Wish.Core.Singleton<global::ReceivedItemTracker>.Instance.GetHaveReceivedForAllPlayers(item);
				_ = global::Wish.Core.Singleton<global::TransferStats>.Instance; // KIP-VERIFY: result of Instance get is unused in the original; getter call kept
				if (received)
				{
					break;
				}
				if (endTime < global::UnityEngine.Time.realtimeSinceStartup)
				{
					global::System.Collections.Generic.List<string> clientUIDs = global::Wish.PG.ClientsUtil.GetGameClientUIDs(); // KIP-VERIFY: original called GetGameClientUIDs(m_clientUIDs) then read private static m_clientUIDs (inlined parameterless GetGameClientUIDs)
					for (int i = 0; i < clientUIDs.Count; i++)
					{
						if (!global::Wish.Core.Singleton<global::ReceivedItemTracker>.Instance.GetHasReceivedForPlayer(item, clientUIDs[i])) // KIP-VERIFY: original read private m_itemTrackers[item].m_playerUIDsItemReceived.Contains (inlined GetHasReceivedForPlayer)
						{
							if (!global::Wish.Core.Singleton<global::TargetClientState>.Instance.GetActivePlayerUIDs().Contains(clientUIDs[i])) // KIP-VERIFY: original called private UpdateActivePlayerList then read m_activePlayerUIDs (inlined GetActivePlayerUIDs)
							{
								if (!global::Wish.Core.Singleton<global::TargetClientState>.Instance.GetCatchUpRejoiningClientsAllowed())
								{
									continue;
								}
							}
							if (global::ClientServerSendQueue.Instance.GetAreAnyTransfersToPeer(clientUIDs[i])) // KIP-VERIFY: original inlined the SendQueue<string>.GetAreAnyTransfersToPeer loop over m_clientTransfers
							{
								continue;
							}
							global::ResourceMessageSender.Instance.SendRequirementsMessage(clientUIDs[i]);
						}
					}
					endTime = global::UnityEngine.Time.realtimeSinceStartup + resendManifestPeriodSec;
				}
				if (showNetworkMessage)
				{
					if (s_guiTextDisplayTimeSec < global::UnityEngine.Time.realtimeSinceStartup) // KIP-VERIFY: binary compares against the literal 1.0 (no showTextTime local in this iterator)
					{
						if (!Singleton<global::WaitingForNetworkMessage>.Instance.GetIsEnabled()) // KIP-VERIFY: original tested m_showReason == 0 directly (inlined GetIsEnabled)
						{
							global::Wish.Core.Singleton<global::ServerTelemetryBehaviour>.Instance.SendUX("Network", "Info", "Waiting for Network");
						}
						Singleton<global::WaitingForNetworkMessage>.Instance.SetFlag(global::WaitingForNetworkMessage.ShowReason.WaitingForClients);
					}
				}
				if (nonEssentialTransfersDisableTime < global::UnityEngine.Time.realtimeSinceStartup)
				{
					global::PreemptiveResourceSender.SetEnableNonEssentialTransfers(false); // KIP-VERIFY: original wrote private static ms_nonEssentialTransfersEnabled (inlined setter)
				}
				yield return true;
			}
			_ = global::Wish.Core.Singleton<global::TransferStats>.Instance; // KIP-VERIFY: result of Instance get is unused in the original; getter call kept
			Singleton<global::WaitingForNetworkMessage>.Instance.ClearFlag(global::WaitingForNetworkMessage.ShowReason.WaitingForClients);
			_ = Singleton<global::WishWait>.Instance; // KIP-VERIFY: result of Instance get is unused in the original; getter call kept
			Singleton<GameFlow>.Instance.GameIsWaiting = false;
		}

		protected static global::System.Collections.IEnumerator WaitForAllConnectedPlayersUpToDate()
		{
			Singleton<GameFlow>.Instance.GameIsWaiting = true;
			_ = Singleton<global::WishWait>.Instance; // KIP-VERIFY: result of Instance get is unused in the original; getter call kept
			while (!global::Wish.Core.Singleton<global::TargetClientState>.Instance.GetAllConnectedGamePlayersUpToDate())
			{
				yield return null;
			}
			_ = Singleton<global::WishWait>.Instance; // KIP-VERIFY: result of Instance get is unused in the original; getter call kept
			Singleton<GameFlow>.Instance.GameIsWaiting = false;
		}

		protected static global::System.Collections.IEnumerator ShowContinueButtonAndWaitForPressed(bool skipContinue, bool showText)
		{
			_ = Singleton<global::WishWait>.Instance; // KIP-VERIFY: result of Instance get is unused in the original; getter call kept
			ContinuePressed = skipContinue;
			if (!ContinuePressed)
			{
				global::Wish.Core.Singleton<global::TargetClientState>.Instance.ShowContinueButton(); // KIP-VERIFY: original set private m_continueButton and sent m_extraCommandMessage (action 4, time 0) inline (inlined ShowContinueButton)
			}
			yield return global::CoroutineManager.FireCoroutine<FlowBase>(WaitForAllNetworkTransfers(true), global::CoroutineManager.GameState.kIngame);
			if (!ContinuePressed && showText)
			{
				s_QuestionBar.ShowQuestionBar(global::Localisation.GetString("TapContinueReady"));
			}
			while (!ContinuePressed)
			{
				yield return null;
			}
			global::Wish.Core.Singleton<global::Wish.PG.ClientJoinRequestManager>.Instance.SetPermanentlyRemoveAllowed(true); // KIP-VERIFY: original wrote private m_permanentlyRemoveAllowed directly (inlined SetPermanentlyRemoveAllowed)
			yield return global::CoroutineManager.FireCoroutine<FlowBase>(RemoveDisconnectedServerPlayers(), global::CoroutineManager.GameState.kIngame);
			global::Wish.Core.Singleton<global::Wish.PG.ClientJoinRequestManager>.Instance.SetPermanentlyRemoveAllowed(false);
			if (showText)
			{
				s_QuestionBar.HideQuestionBar();
			}
			_ = Singleton<global::WishWait>.Instance; // KIP-VERIFY: result of Instance get is unused in the original; getter call kept
		}

		private static global::System.Collections.IEnumerator RemoveDisconnectedServerPlayers()
		{
			bool removed = global::OnlineLookup.Manager.GetCommonManager().PermanentlyRemoveDisconnectedServerPlayers();
			global::Wish.PG.ClientsUtil.Instance.MakeSlotsContiguous();
			yield return global::CoroutineManager.FireCoroutine<FlowBase>(WaitForAllNetworkTransfers(true), global::CoroutineManager.GameState.kIngame);
			if (removed)
			{
				global::Wish.Core.Singleton<global::Wish.PG.PlayerManager>.Instance.SetPlayerNames();
				global::ClientOtherClientDetails.SendPlayerLeftMessages();
				global::ClientOtherClientDetails.PopulateClientsWithOtherClientDetails();
			}
			yield return global::CoroutineManager.FireCoroutine<FlowBase>(WaitForAllNetworkTransfers(true), global::CoroutineManager.GameState.kIngame);
		}

		public static global::OnlineSync.GateType GetGateTypeForTrackingItem(global::ReceivedItemTracker.Item itemType, bool tracking)
		{
			if (itemType == global::ReceivedItemTracker.Item.ResourcesConfirmation)
			{
				return global::OnlineSync.GateType.ChangeItemTrackingState_ResourcesConfirmation_start;
			}
			return global::OnlineSync.GateType.NoValue;
		}

		protected static global::System.Collections.IEnumerator SetTrackingItem(global::ReceivedItemTracker.Item itemType, bool tracking)
		{
			_ = Singleton<global::WishWait>.Instance; // KIP-VERIFY: result of Instance get is unused in the original; getter call kept
			yield return null;
			global::Wish.Core.Singleton<global::ReceivedItemTracker>.Instance.SetTrackingItem(itemType, tracking);
			_ = Singleton<global::WishWait>.Instance; // KIP-VERIFY: result of Instance get is unused in the original; getter call kept
		}

		public static global::System.Collections.IEnumerator WaitForSpeechToFinishOrTimeout()
		{
			yield return global::CoroutineManager.FireCoroutine<FlowBase>(Singleton<CommentaryManager>.Instance.WaitForSpeechToFinishOrTimeout(), global::CoroutineManager.GameState.kIngame);
		}

		public static void Initialise()
		{
			if (!s_Initialised)
			{
				s_DefaultTimer = Singleton<global::DefaultTimer>.Instance;
				s_QuestionBar = global::UnityEngine.GameObject.Find("New UI/QuestionText").GetComponent<QuestionBar>();
				s_CurrentCategory = global::UnityEngine.GameObject.Find("New UI/SelectedCategory").GetComponent<CategoryDisplay>();
				s_Initialised = true;
			}
		}

		protected static global::System.Collections.IEnumerator SetPlayerImageResourcesRequired<T>()
		{
			yield return SetTrackingItem(global::ReceivedItemTracker.Item.ResourcesConfirmation, false);
			yield return SetTrackingItem(global::ReceivedItemTracker.Item.ResourcesConfirmation, true);
			if (!global::OnlineLookup.Manager.IsOnlineGameActive || global::OnlineLookup.Manager.IsHost)
			{
				global::Wish.PG.ResourceRequirements.Instance.SetAllRequirements(global::Wish.PG.ResourceRequirements.Requirement.SafeToUnload);
				for (int n = 0; n < global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance.GetCount(); n++)
				{
					KIPClient kipClient = Clients_KIPExtensionMethods.GetNthKIPClient(global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance, n);
					global::System.Guid key = global::Wish.Core.Singleton<global::Wish.PG.PlayerManager>.Instance.GetPortraitGUIDForPlayer(kipClient.UID, true);
					kipClient.ResourceGUIDForDistribution = key;
					global::Wish.PG.ResourceRequirements.Instance.SetRequirement(key, global::Wish.PG.ResourceRequirements.Requirement.Required); // KIP-VERIFY: original did m_requirements[key] = Required then DeleteNoRequirementNullResources (inlined SetRequirement with sanityCheck default)
				}
				global::ResourceMessageSender.Instance.SendOnlineGlobalRequirementsMessages();
			}
			yield return SetTrackingItem(global::ReceivedItemTracker.Item.ResourcesConfirmation, true);
			global::ResourceMessageSender.Instance.SendRequirementsMessageToAll();
			yield return WaitForResourcesConfirmations(30f, true);
			yield return SetTrackingItem(global::ReceivedItemTracker.Item.ResourcesConfirmation, false);
		}

		public static bool ContinuePressed { get; set; }
		public static global::KnowledgeIsPower.CategoryDisplay CategoryDisplayLabel
		{
			get
			{
				return s_CurrentCategory;
			}
		}
	}
}
