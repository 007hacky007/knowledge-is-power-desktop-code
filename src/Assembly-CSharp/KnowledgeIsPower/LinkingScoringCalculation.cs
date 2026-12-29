namespace KnowledgeIsPower
{
	public class LinkingScoringCalculation : global::KnowledgeIsPower.FlowBase
	{
		public LinkingScoringCalculation() { }

		public static global::System.Collections.IEnumerator LinkingScoringCalculation_Internal()
		{
			global::Wish.PG.PlayerManager playerManager = global::Wish.Core.Singleton<global::Wish.PG.PlayerManager>.Instance;
			global::TargetClientState targetClientState = global::Wish.Core.Singleton<global::TargetClientState>.Instance;
			global::KnowledgeIsPower.RoundManager roundManager = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.RoundManager>.Instance;
			s_DefaultTimer.StopTimer();
			yield return global::KnowledgeIsPower.Singleton<global::CoroutineManager>.Instance.StartCoroutine(WaitForAllNetworkTransfers(true));
			int currentPlayers = global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance.GetCount();
			AwardQuestionScores(playerManager, currentPlayers);
			targetClientState.SetHoldingScreen(string.Empty, global::NetworkLibrary.eHoldingScreenType.LOOK_AT_TV); // KIP-VERIFY: original inlined SetHoldingScreen (m_continueButton=false, SetAllPlayersTargetMode(2), holding message action 5, type 4, OtherPlayerIndex -1, SendToActiveClients_IfOfflineOrHost)
			global::PreemptiveResourceSender.SetEnableNonEssentialTransfers(true); // KIP-VERIFY: original wrote ms_nonEssentialTransfersEnabled directly
			global::PreemptiveResourceSender.SetEnableThumbnailSending(global::OnlineLookup.Manager.IsOnlineGameActive); // KIP-VERIFY: interface slot 0x12 on IOnlineManager (bool getter), guessed IsOnlineGameActive; wrote ms_thumbnailSendingEnabled directly
		}

		private static void AwardQuestionScores(global::Wish.PG.PlayerManager playerManager, int currentPlayers)
		{
			global::System.Collections.Generic.List<string> sorted = new global::System.Collections.Generic.List<string>();
			for (int n = 0; n < currentPlayers; n++)
			{
				string uid = global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance.GetNthClient(n).UID;
				playerManager.GetPlayer(uid);
				if (sorted.Count < 1)
				{
					sorted.Add(uid);
				}
				else
				{
					for (int i = 0; i < sorted.Count; i++)
					{
						global::Wish.PG.Player player = playerManager.GetPlayer(uid);
						int answer = -2;
						if (player != null)
						{
							answer = player.AnswerValue;
						}
						global::Wish.PG.Player other = playerManager.GetPlayer(sorted[i]);
						int otherAnswer = -2;
						if (other != null)
						{
							otherAnswer = other.AnswerValue;
						}
						if (otherAnswer < answer)
						{
							sorted.Insert(i, uid);
							break;
						}
						player = playerManager.GetPlayer(uid);
						answer = -2;
						if (player != null)
						{
							answer = player.AnswerValue;
						}
						other = playerManager.GetPlayer(sorted[i]);
						otherAnswer = -2;
						if (other != null)
						{
							otherAnswer = other.AnswerValue;
						}
						if (answer == otherAnswer)
						{
							global::KnowledgeIsPower.KIPClient kipClient = global::KnowledgeIsPower.Clients_KIPExtensionMethods.GetKIPClient(global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance, uid);
							float answerTime = -1f;
							if (kipClient != null)
							{
								answerTime = kipClient.AnswerTime;
							}
							global::KnowledgeIsPower.KIPClient otherClient = global::KnowledgeIsPower.Clients_KIPExtensionMethods.GetKIPClient(global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance, sorted[i]);
							float otherTime = -1f;
							if (otherClient != null)
							{
								otherTime = otherClient.AnswerTime;
							}
							if (answerTime <= otherTime)
							{
								sorted.Insert(i, uid);
								break;
							}
							i++;
							sorted.Insert(i, uid);
							break;
						}
					}
				}
				if (!sorted.Contains(uid))
				{
					sorted.Add(uid);
				}
			}
			int remaining = currentPlayers;
			int rank = -1;
			float previous = -1f;
			for (int j = 0; j < sorted.Count; j++)
			{
				global::Wish.PG.Player player = playerManager.GetPlayer(sorted[j]);
				if (player != null && player.AnswerValue >= 1)
				{
					float value = (float)player.AnswerValue;
					rank++;
					int place = 0;
					if (value != previous)
					{
						place = rank;
					}
					if (value != previous)
					{
						rank = 0;
					}
					remaining -= place;
					global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.KIPPlayerManager>.Instance.AwardScore(sorted[j], remaining * 100, global::KnowledgeIsPower.KIPClient.Score.ScoreType.kAnswerScore);
					previous = value;
				}
			}
		}
	}
}
