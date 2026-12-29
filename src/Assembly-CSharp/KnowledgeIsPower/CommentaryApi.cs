namespace KnowledgeIsPower
{
	public static class CommentaryApi : object
	{
		private static int[] s_votes = new int[4];
		private static global::System.Collections.Generic.List<global::KnowledgeIsPower.FinalRoundScore> s_scoreOrder = new global::System.Collections.Generic.List<global::KnowledgeIsPower.FinalRoundScore>(6); // KIP-VERIFY: cctor allocated the backing array with 6 elements directly (List capacity ctor)
		public static int CurrentQuestionNumber(bool includeChallenges = false)
		{
			return global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.RoundManager>.Instance.CurrentIterationOfGame + 1;
		}

		public static int AmountOfPlayersInGame()
		{
			return global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance.GetCount();
		}

		public static int AmountOfPlayersSelectedDoor()
		{
			int num = 0;
			int count = global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance.GetCount();
			global::KnowledgeIsPower.KIPPlayerManager kipPlayerManager = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.KIPPlayerManager>.Instance;
			for (int n = 0; n < count; n++)
			{
				string uid = global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance.GetNthClient(n).UID;
				global::KnowledgeIsPower.KIPClient kipClient = global::KnowledgeIsPower.Clients_KIPExtensionMethods.GetKIPClient(global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance, uid);
				int selection = -2;
				if (kipClient != null)
				{
					selection = kipClient.CategorySelection;
				}
				if (selection >= 0)
				{
					num++;
				}
			}
			return num;
		}

		public static int AmountOfPlayersSelectedCategory()
		{
			return global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.QuestionManager>.Instance.GetCurrentChoice().TotalPlayersPicked;
		}

		public static global::KnowledgeIsPower.CommentaryApi.CommentarySplit GetSelectedCategorySplit()
		{
			int previous = 0;
			int nonEmpty = 0;
			global::System.Collections.Generic.List<global::KnowledgeIsPower.QuestionManager.CurrentChoice> choices = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.QuestionManager>.Instance.PossibleSubCategorys();
			for (int i = 0; i < choices.Count; i++)
			{
				int picked = choices[i].TotalPlayersPicked;
				if (picked != 0)
				{
					if (previous != 0 && picked != previous)
					{
						return global::KnowledgeIsPower.CommentaryApi.CommentarySplit.None;
					}
					nonEmpty++;
					previous = picked;
				}
			}
			// switch compiled to a lookup table at 0x1211b00: {TwoWay, ThreeWay, Anarchy, None...} indexed by nonEmpty - 2
			switch (nonEmpty)
			{
			case 2:
				return global::KnowledgeIsPower.CommentaryApi.CommentarySplit.TwoWay;
			case 3:
				return global::KnowledgeIsPower.CommentaryApi.CommentarySplit.ThreeWay;
			case 4:
				return global::KnowledgeIsPower.CommentaryApi.CommentarySplit.Anarchy;
			default:
				return global::KnowledgeIsPower.CommentaryApi.CommentarySplit.None;
			}
		}

		public static int AmountOfPlayersWhoVetoed()
		{
			int num = 0;
			global::Wish.PG.Clients clients = global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance;
			int count = clients.GetCount();
			for (int n = 0; n < count; n++)
			{
				global::KnowledgeIsPower.KIPPlayerManager kipPlayerManager = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.KIPPlayerManager>.Instance;
				string uid = clients.GetNthClient(n).UID;
				global::KnowledgeIsPower.KIPClient kipClient = global::KnowledgeIsPower.Clients_KIPExtensionMethods.GetKIPClient(global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance, uid);
				int selection = -2;
				if (kipClient != null)
				{
					selection = kipClient.CategorySelectionOverride;
				}
				if (selection >= 0)
				{
					num++;
				}
			}
			return num;
		}

		public static int AmountOfPlayersOnVetoedDoor()
		{
			return global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.QuestionManager>.Instance.GetCurrentChoice().TotalPlayersPicked;
		}

		public static string SuccessfullVetoPlayerID()
		{
			string result = string.Empty;
			for (int n = 0; n < global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance.GetCount(); n++)
			{
				string uid = global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance.GetNthClient(n).UID;
				global::KnowledgeIsPower.KIPPlayerManager kipPlayerManager = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.KIPPlayerManager>.Instance;
				global::KnowledgeIsPower.KIPClient kipClient = global::KnowledgeIsPower.Clients_KIPExtensionMethods.GetKIPClient(global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance, uid);
				if (kipClient != null && kipClient.CategorySelectionOverride == 1)
				{
					return uid;
				}
			}
			return result;
		}

		public static int AmountOfPlayersWhoSelectedADoor()
		{
			int num = 0;
			global::System.Collections.Generic.List<global::KnowledgeIsPower.QuestionManager.CurrentChoice> choices = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.QuestionManager>.Instance.PossibleSubCategorys();
			for (int i = 0; i < choices.Count; i++)
			{
				num += choices[i].TotalPlayersPicked;
			}
			return num;
		}

		public static int AmountOfSelectedDoors()
		{
			int num = 0;
			global::System.Collections.Generic.List<global::KnowledgeIsPower.QuestionManager.CurrentChoice> choices = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.QuestionManager>.Instance.PossibleSubCategorys();
			for (int i = 0; i < choices.Count; i++)
			{
				if (choices[i].TotalPlayersPicked > 0)
				{
					num++;
				}
			}
			return num;
		}

		public static int AmountOfPlayersOnLeastPopularDoor()
		{
			global::System.Collections.Generic.List<global::KnowledgeIsPower.QuestionManager.CurrentChoice> choices = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.QuestionManager>.Instance.PossibleSubCategorys();
			int least = int.MaxValue;
			for (int i = 0; i < choices.Count; i++)
			{
				int picked = choices[i].TotalPlayersPicked;
				if (picked != 0 && picked < least)
				{
					least = picked;
				}
			}
			return least;
		}

		public static bool IsPlayerInLead(string id)
		{
			int n = 0;
			bool result = false;
			int highest = int.MinValue;
			while (n < global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance.GetCount())
			{
				string a = global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance.GetNthClient(n).UID;
				global::KnowledgeIsPower.KIPClient kipClient = global::KnowledgeIsPower.Clients_KIPExtensionMethods.GetNthKIPClient(global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance, n);
				int score = kipClient.GetScore(global::KnowledgeIsPower.KIPClient.Score.ScoreType.kGameScore); // KIP-VERIFY: original read m_Score.m_GameScore directly (inlined GetScore)
				if (score < highest)
				{
					score = highest;
				}
				else
				{
					result |= string.Equals(a, id);
				}
				n++;
				highest = score;
			}
			return result;
		}

		public static bool IsPlayerLast(string id)
		{
			int n = 0;
			bool result = false;
			int lowest = int.MaxValue;
			while (n < global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance.GetCount())
			{
				string a = global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance.GetNthClient(n).UID;
				global::KnowledgeIsPower.KIPClient kipClient = global::KnowledgeIsPower.Clients_KIPExtensionMethods.GetNthKIPClient(global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance, n);
				int score = kipClient.GetScore(global::KnowledgeIsPower.KIPClient.Score.ScoreType.kGameScore); // KIP-VERIFY: original read m_Score.m_GameScore directly (inlined GetScore)
				if (lowest < score)
				{
					score = lowest;
				}
				else
				{
					result |= string.Equals(a, id);
				}
				n++;
				lowest = score;
			}
			return result;
		}

		public static int TotalPowerPlaysAppliedToPlayer(string id, bool includeX2 = false, bool includeBet = false)
		{
			global::KnowledgeIsPower.PowerPlayManager powerPlayManager = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.PowerPlayManager>.Instance;
			global::KnowledgeIsPower.KIPClient kipClient = global::Wish.PG.IClients_ExtensionMethods.GetClient(global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance, id) as global::KnowledgeIsPower.KIPClient;
			int num = 0;
			foreach (global::KnowledgeIsPower.KIPClient.AssignedPowerPlay assigned in kipClient.AssignedPowerPlays)
			{
				int powerPlayId = assigned.PowerPlayId;
				if (includeBet)
				{
					if (!includeX2 && powerPlayManager.GetPowerByID(powerPlayId).m_Type == global::KnowledgeIsPower.PowerPlay.PowerType.kFlashpoints)
					{
						continue;
					}
				}
				else if (powerPlayManager.GetPowerByID(powerPlayId).m_Type == global::KnowledgeIsPower.PowerPlay.PowerType.kBet || (!includeX2 && powerPlayManager.GetPowerByID(powerPlayId).m_Type == global::KnowledgeIsPower.PowerPlay.PowerType.kFlashpoints))
				{
					continue;
				}
				num++;
			}
			return num;
		}

		public static int TotalPowerPlaysApplied(bool includeX2 = false, bool includeBet = false)
		{
			int num = 0;
			global::Wish.PG.Clients clients = global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance;
			int count = clients.GetCount();
			for (int n = 0; n < count; n++)
			{
				string id = clients.GetNthClient(n).UID;
				num += TotalPowerPlaysAppliedToPlayer(id, includeX2, includeBet);
			}
			return num;
		}

		public static int AmountOfPlayersAnswered()
		{
			global::Wish.PG.Clients clients = global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance;
			int num = 0;
			global::Wish.PG.PlayerManager playerManager = global::Wish.Core.Singleton<global::Wish.PG.PlayerManager>.Instance;
			int count = clients.GetCount();
			for (int n = 0; n < count; n++)
			{
				global::Wish.PG.Player player = playerManager.GetPlayer(clients.GetNthClient(n).UID);
				if (player != null && player.AnswerValue != -2)
				{
					int answerValue = playerManager.GetAnswerValue(clients.GetNthClient(n).UID); // KIP-VERIFY: original inlined GetPlayer + null check (-2 default), assumed GetAnswerValue
					if (answerValue != -1)
					{
						num++;
					}
				}
			}
			return num;
		}

		public static int AmountOfPlayersOnPopularAnswer()
		{
			ResetVotes();
			global::Wish.PG.Clients clients = global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance;
			int num = 0;
			global::Wish.PG.PlayerManager playerManager = global::Wish.Core.Singleton<global::Wish.PG.PlayerManager>.Instance;
			int count = clients.GetCount();
			for (int n = 0; n < count; n++)
			{
				global::Wish.PG.Player player = playerManager.GetPlayer(clients.GetNthClient(n).UID);
				if (player != null)
				{
					int answerValue = player.AnswerValue;
					if (answerValue >= 0)
					{
						s_votes[answerValue]++;
						if (s_votes[answerValue] > num)
						{
							num = s_votes[answerValue];
						}
					}
				}
			}
			return num;
		}

		public static int AmountOfPlayersOnLeastPopularAnswer()
		{
			ResetVotes();
			global::Wish.PG.Clients clients = global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance;
			global::Wish.PG.PlayerManager playerManager = global::Wish.Core.Singleton<global::Wish.PG.PlayerManager>.Instance;
			int count = clients.GetCount();
			for (int n = 0; n < count; n++)
			{
				global::Wish.PG.Player player = playerManager.GetPlayer(clients.GetNthClient(n).UID);
				if (player != null)
				{
					int answerValue = player.AnswerValue;
					if (answerValue >= 0)
					{
						s_votes[answerValue]++;
					}
				}
			}
			int least = int.MaxValue;
			for (int i = 0; i < s_votes.Length; i++)
			{
				if (s_votes[i] > 0 && s_votes[i] < least)
				{
					least = s_votes[i];
				}
			}
			return least;
		}

		public static global::KnowledgeIsPower.CommentaryApi.CommentarySplit GetAnswerSplit()
		{
			ResetVotes();
			global::Wish.PG.Clients clients = global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance;
			global::Wish.PG.PlayerManager playerManager = global::Wish.Core.Singleton<global::Wish.PG.PlayerManager>.Instance;
			int count = clients.GetCount();
			for (int n = 0; n < count; n++)
			{
				global::Wish.PG.Player player = playerManager.GetPlayer(clients.GetNthClient(n).UID);
				if (player != null)
				{
					int answerValue = player.AnswerValue;
					if (answerValue >= 0)
					{
						s_votes[answerValue]++;
					}
				}
			}
			int distinct = 0;
			int previous = 0;
			for (int i = 0; i < s_votes.Length; i++)
			{
				if (s_votes[i] != 0)
				{
					if (previous != 0 && s_votes[i] != previous)
					{
						return global::KnowledgeIsPower.CommentaryApi.CommentarySplit.None;
					}
					distinct++;
					previous = s_votes[i];
				}
			}
			// switch compiled to a lookup table at 0x1311d00: {TwoWay, ThreeWay, Anarchy, None} indexed by distinct - 2
			switch (distinct)
			{
			case 2:
				return global::KnowledgeIsPower.CommentaryApi.CommentarySplit.TwoWay;
			case 3:
				return global::KnowledgeIsPower.CommentaryApi.CommentarySplit.ThreeWay;
			case 4:
				return global::KnowledgeIsPower.CommentaryApi.CommentarySplit.Anarchy;
			default:
				return global::KnowledgeIsPower.CommentaryApi.CommentarySplit.None;
			}
		}

		private static void ResetVotes()
		{
			for (int i = 0; i < s_votes.Length; i++)
			{
				s_votes[i] = 0;
			}
		}

		public static int AmountOfPlayersOnCorrectAnswer()
		{
			int correctAnswerIndex = global::KnowledgeIsPower.TriviaScoringCalculation.GetCorrectAnswerIndex();
			global::Wish.PG.PlayerManager playerManager = global::Wish.Core.Singleton<global::Wish.PG.PlayerManager>.Instance;
			int num = 0;
			global::Wish.PG.Clients clients = global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance;
			int count = clients.GetCount();
			for (int n = 0; n < count; n++)
			{
				int answerValue = playerManager.GetAnswerValue(clients.GetNthClient(n).UID); // KIP-VERIFY: original inlined GetPlayer + null check (-2 default), assumed GetAnswerValue
				if (answerValue == correctAnswerIndex)
				{
					num++;
				}
			}
			return num;
		}

		public static int GetNumberOfPowerPlaysOfType(global::KnowledgeIsPower.PowerPlay.PowerType powerType)
		{
			int powerPlayID = 0;
			global::System.Collections.Generic.List<string> targetPlayerIds = null;
			global::Wish.PG.PlayerManager playerManager = global::Wish.Core.Singleton<global::Wish.PG.PlayerManager>.Instance;
			global::KnowledgeIsPower.PowerPlayManager powerPlayManager = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.PowerPlayManager>.Instance;
			global::KnowledgeIsPower.KIPPlayerManager kipPlayerManager = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.KIPPlayerManager>.Instance;
			int num = 0;
			int count = global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance.GetCount();
			for (int n = 0; n < count; n++)
			{
				string uid = global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance.GetNthClient(n).UID;
				playerManager.GetPlayerSlotIndex(uid);
				kipPlayerManager.GetQuestionPowerPlayForPlayer(uid, out powerPlayID, out targetPlayerIds);
				global::KnowledgeIsPower.PowerPlay powerPlay = powerPlayManager.GetPowerByID(powerPlayID);
				if (powerPlay != null)
				{
					if (powerPlay.m_Type == powerType)
					{
						num++;
					}
				}
			}
			return num;
		}

		public static bool CompareLeaderCount()
		{
			global::KnowledgeIsPower.KIPPlayerManager kipPlayerManager = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.KIPPlayerManager>.Instance;
			int lastChallengeLeaders = 0;
			global::Wish.PG.Clients clients = global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance;
			int leaders = 0;
			int count = clients.GetCount();
			for (int n = 0; n < count; n++)
			{
				global::KnowledgeIsPower.KIPClient kipClient = global::KnowledgeIsPower.Clients_KIPExtensionMethods.GetNthKIPClient(clients, n);
				int position = kipPlayerManager.GetPositionForScore(kipClient.GetScore(global::KnowledgeIsPower.KIPClient.Score.ScoreType.kGameScore), global::KnowledgeIsPower.KIPClient.Score.ScoreType.kGameScore); // KIP-VERIFY: original read m_Score.m_GameScore directly (inlined GetScore)
				if (kipClient.LastChallengePosition == 1)
				{
					lastChallengeLeaders++;
				}
				if (position == 1)
				{
					leaders++;
				}
			}
			return leaders == lastChallengeLeaders;
		}

		public static bool CompareLeaderId()
		{
			global::KnowledgeIsPower.KIPPlayerManager kipPlayerManager = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.KIPPlayerManager>.Instance;
			int lastChallengeLeaders = 0;
			global::Wish.PG.Clients clients = global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance;
			int leaders = 0;
			int count = clients.GetCount();
			for (int n = 0; n < count; n++)
			{
				global::KnowledgeIsPower.KIPClient kipClient = global::KnowledgeIsPower.Clients_KIPExtensionMethods.GetNthKIPClient(clients, n);
				int position = kipPlayerManager.GetPositionForScore(kipClient.GetScore(global::KnowledgeIsPower.KIPClient.Score.ScoreType.kGameScore), global::KnowledgeIsPower.KIPClient.Score.ScoreType.kGameScore); // KIP-VERIFY: original read m_Score.m_GameScore directly (inlined GetScore)
				if (kipClient.LastChallengePosition == 1)
				{
					lastChallengeLeaders++;
					if (position == 1)
					{
						leaders++;
					}
				}
			}
			return lastChallengeLeaders == 1 && leaders == 1;
		}

		public static int AmountOfLeaders()
		{
			global::KnowledgeIsPower.KIPPlayerManager kipPlayerManager = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.KIPPlayerManager>.Instance;
			int num = 0;
			global::Wish.PG.Clients clients = global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance;
			int count = clients.GetCount();
			for (int n = 0; n < count; n++)
			{
				global::KnowledgeIsPower.KIPClient kipClient = global::KnowledgeIsPower.Clients_KIPExtensionMethods.GetNthKIPClient(clients, n);
				int position = kipPlayerManager.GetPositionForScore(kipClient.GetScore(global::KnowledgeIsPower.KIPClient.Score.ScoreType.kGameScore), global::KnowledgeIsPower.KIPClient.Score.ScoreType.kGameScore); // KIP-VERIFY: original read m_Score.m_GameScore directly (inlined GetScore)
				if (position == 1)
				{
					num++;
				}
			}
			return num;
		}

		public static int AmountOfChallengesPlayed()
		{
			return global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.RoundManager>.Instance.TotalChallengesComplete; // KIP-VERIFY: original inlined the m_Rounds loop counting m_isChallenge up to m_CurrentRoundIndex
		}

		public static bool IsChallengeRound()
		{
			return global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.RoundManager>.Instance.CurrentRoundPair.m_isChallenge;
		}

		public static int GetNumberOfChallengeWinners(out string winnerPlayerID, out int maxHeight)
		{
			global::Wish.PG.Clients clients = global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance;
			int count = clients.GetCount();
			int num = 0;
			global::Wish.PG.PlayerManager playerManager = global::Wish.Core.Singleton<global::Wish.PG.PlayerManager>.Instance;
			winnerPlayerID = string.Empty;
			maxHeight = 0;
			for (int n = 0; n < count; n++)
			{
				global::KnowledgeIsPower.KIPClient kipClient = global::KnowledgeIsPower.Clients_KIPExtensionMethods.GetNthKIPClient(clients, n);
				if (kipClient != null)
				{
					int answerValue = playerManager.GetAnswerValue(kipClient.UID); // KIP-VERIFY: original inlined GetPlayer + null check (-2 default), assumed GetAnswerValue
					if (maxHeight < answerValue)
					{
						maxHeight = answerValue;
						winnerPlayerID = kipClient.UID;
						num = 1;
					}
					else if (answerValue == maxHeight)
					{
						num++;
						winnerPlayerID = string.Empty;
					}
				}
			}
			return num;
		}

		public static int FinaleQuestionNumber()
		{
			return global::KnowledgeIsPower.FinalRoundFlow.IterationCount;
		}

		public static int SizeOfStepLead()
		{
			global::System.Collections.Generic.List<global::KnowledgeIsPower.FinalRoundScore> scores = global::KnowledgeIsPower.FinalRoundFlow.Scores; // KIP-VERIFY: original read FinalRoundFlow.s_scoreOrder directly (inlined Scores getter)
			global::KnowledgeIsPower.FinalRoundFlow.ScoreComparer.SortStep = true;
			scores.Sort(global::KnowledgeIsPower.FinalRoundFlow.ScoreComparer);
			global::KnowledgeIsPower.FinalRoundFlow.ScoreComparer.SortStep = false;
			return scores[0].Step - scores[1].Step;
		}

		public static int NumberOfPlayersInEndZone()
		{
			int num = 0;
			global::System.Collections.Generic.List<global::KnowledgeIsPower.FinalRoundScore> scores = global::KnowledgeIsPower.FinalRoundFlow.Scores; // KIP-VERIFY: original read FinalRoundFlow.s_scoreOrder directly (inlined Scores getter)
			for (int i = 0; i < scores.Count; i++)
			{
				if (scores[i].InDanger)
				{
					num++;
				}
			}
			return num;
		}

		public static int WinnerStartingPosition()
		{
			global::System.Collections.Generic.List<global::KnowledgeIsPower.FinalRoundScore> scores = global::KnowledgeIsPower.FinalRoundFlow.Scores; // KIP-VERIFY: original read FinalRoundFlow.s_scoreOrder directly (inlined Scores getter)
			global::KnowledgeIsPower.KIPPlayerManager kipPlayerManager = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.KIPPlayerManager>.Instance;
			global::KnowledgeIsPower.FinalRoundFlow.ScoreComparer.SortStep = true;
			scores.Sort(global::KnowledgeIsPower.FinalRoundFlow.ScoreComparer);
			global::KnowledgeIsPower.FinalRoundFlow.ScoreComparer.SortStep = false;
			int score = kipPlayerManager.GetScoreForPlayer(scores[0].PlayerId, global::KnowledgeIsPower.KIPClient.Score.ScoreType.kGameScore);
			return kipPlayerManager.GetPositionForScore(score, global::KnowledgeIsPower.KIPClient.Score.ScoreType.kGameScore);
		}

		public static int CurrentFinaleLeaderID(out string winnerPlayerID)
		{
			s_scoreOrder.Clear();
			for (int i = 0; i < global::KnowledgeIsPower.FinalRoundFlow.Scores.Count; i++)
			{
				s_scoreOrder.Add(global::KnowledgeIsPower.FinalRoundFlow.Scores[i]);
			}
			global::KnowledgeIsPower.FinalRoundFlow.ScoreComparer.SortStep = true;
			s_scoreOrder.Sort(global::KnowledgeIsPower.FinalRoundFlow.ScoreComparer);
			global::KnowledgeIsPower.FinalRoundFlow.ScoreComparer.SortStep = false;
			int count = 1;
			int step = s_scoreOrder[0].Step;
			winnerPlayerID = s_scoreOrder[0].PlayerId;
			for (int j = 1; j < s_scoreOrder.Count; j++)
			{
				if (s_scoreOrder[j].Step == step)
				{
					count++;
					winnerPlayerID = string.Empty;
				}
				else if (s_scoreOrder[j].Step < step)
				{
					return count;
				}
			}
			return count;
		}

		public enum CommentarySplit : int
		{
			None = 0,
			TwoWay = 1,
			ThreeWay = 2,
			Anarchy = 3,
		}
	}
}
