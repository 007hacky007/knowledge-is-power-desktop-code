namespace KnowledgeIsPower
{
	public class QuestionDataImporter : global::KnowledgeIsPower.SimpleSingleton<global::KnowledgeIsPower.QuestionDataImporter>
	{
		public QuestionDataImporter() { }

		public void Initialise()
		{
			LoadGlobalAndLocalisedQuestionData("QuestionData/KIP_Trivia", global::KnowledgeIsPower.Round.RoundType.kTrivia, new global::System.Action<string[]>(ImportMultiTextTriviaQuestion));
			LoadGlobalAndLocalisedQuestionData("QuestionData/KIP_Sorting", global::KnowledgeIsPower.Round.RoundType.kSorting, new global::System.Action<string[]>(ImportMultiTextSortingQuestion));
			LoadGlobalAndLocalisedQuestionData("QuestionData/KIP_Linking", global::KnowledgeIsPower.Round.RoundType.kLinking, new global::System.Action<string[]>(ImportLinkingQuestion));
			LoadGlobalAndLocalisedQuestionData("QuestionData/KIP_Finale", global::KnowledgeIsPower.Round.RoundType.kFinalRound, new global::System.Action<string[]>(ImportFinalRoundQuestion));
			LoadCuratedTriviaQuestionData("QuestionData/E3_Curated_QuestionText");
			global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.QuestionManager>.Instance.PostImportQuestionDataInitialise();
			global::System.Collections.Generic.List<global::GameMemorySave.GameData.LooseQuestion> looseQuestions = global::KnowledgeIsPower.Singleton<global::GameMemorySave>.Instance.data.LooseQuestions; // KIP-VERIFY: original read GameMemorySave.gameMemorySave.LooseQuestions directly (inlined data getter)
			global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.QuestionManager>.Instance.BurnQuestionsFromLooseList(looseQuestions);
			global::UnityEngine.Resources.UnloadUnusedAssets();
		}

		private void LoadGlobalAndLocalisedQuestionData(string filename, global::KnowledgeIsPower.Round.RoundType roundType, global::System.Action<string[]> questionImporter)
		{
			global::Localisation unusedLocalisation = global::KnowledgeIsPower.Singleton<global::Localisation>.Instance;
			global::Localisation localisation = global::KnowledgeIsPower.Singleton<global::Localisation>.Instance;
			global::Localisation.LocaleCode currentLocale = localisation.CurrentLocale;
			string localeString = currentLocale.ToString();
			if (localeString.Length > 2)
			{
				localeString = localeString.Insert(2, "-");
			}
			global::System.Collections.Generic.List<string> killedQuestionIDs = new global::System.Collections.Generic.List<string>();
			LoadKillList(string.Concat(filename, "_KillList_", localeString), roundType, ref killedQuestionIDs);
			string globalFilename = string.Concat(filename, "_QuestionText");
			string localisedFilename = string.Concat(globalFilename, "_", localeString);
			LoadQuestionData(globalFilename, roundType, questionImporter, killedQuestionIDs);
			LoadQuestionData(localisedFilename, roundType, questionImporter, killedQuestionIDs);
		}

		private void LoadKillList(string localisedKillListFilename, global::KnowledgeIsPower.Round.RoundType roundType, ref global::System.Collections.Generic.List<string> killedQuestionIDs)
		{
			global::System.Collections.Generic.List<string> questionPrefixList = null;
			killedQuestionIDs.Clear();
			global::UnityEngine.TextAsset textAsset = global::UnityEngine.Resources.Load<global::UnityEngine.TextAsset>(localisedKillListFilename);
			if (textAsset != null)
			{
				questionPrefixList = null;
				global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.RoundManager>.Instance.GetQuestionPrefixListFromRoundType(roundType, out questionPrefixList);
				if (questionPrefixList != null)
				{
					char[] separator = new char[2] { '\r', '\n' };
					string[] lines = textAsset.text.Split(separator, global::System.StringSplitOptions.RemoveEmptyEntries);
					for (int i = 0; i < lines.Length; i++)
					{
						string line = lines[i];
						if (questionPrefixList.Contains(line.Substring(0, 3)))
						{
							killedQuestionIDs.Add(line);
						}
					}
				}
			}
		}

		private void LoadQuestionData(string filename, global::KnowledgeIsPower.Round.RoundType roundType, global::System.Action<string[]> questionImporter, global::System.Collections.Generic.List<string> killedQuestionIDs)
		{
			global::System.Collections.Generic.List<string> questionPrefixList = null;
			global::UnityEngine.TextAsset textAsset = global::UnityEngine.Resources.Load<global::UnityEngine.TextAsset>(filename);
			if (textAsset != null)
			{
				questionPrefixList = null;
				global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.RoundManager>.Instance.GetQuestionPrefixListFromRoundType(roundType, out questionPrefixList);
				if (questionPrefixList != null)
				{
					char[] lineSeparator = new char[2] { '\r', '\n' };
					char[] columnSeparator = new char[1] { '\t' };
					string[] lines = textAsset.text.Split(lineSeparator, global::System.StringSplitOptions.RemoveEmptyEntries);
					for (int i = 0; i < lines.Length; i++)
					{
						string[] entries = lines[i].Split(columnSeparator);
						if (!killedQuestionIDs.Contains(entries[global::KnowledgeIsPower.QuestionImportConfiguration._QuestionID]))
						{
							string questionID = entries[global::KnowledgeIsPower.QuestionImportConfiguration._QuestionID];
							if (questionPrefixList.Contains(questionID.Substring(0, 3)))
							{
								questionImporter(entries);
							}
						}
					}
				}
			}
		}

		private void ImportMultiTextTriviaQuestion(string[] entries)
		{
			global::System.Collections.Generic.List<string> tiers = null;
			global::KnowledgeIsPower.MultiTextTriviaQuestionSet.MultiTextTriviaQuestion question = new global::KnowledgeIsPower.MultiTextTriviaQuestionSet.MultiTextTriviaQuestion();
			global::System.Collections.Generic.List<global::KnowledgeIsPower.MultiTextTriviaQuestionSet.MultiTextTriviaAnswer> textAnswers = new global::System.Collections.Generic.List<global::KnowledgeIsPower.MultiTextTriviaQuestionSet.MultiTextTriviaAnswer>();
			question.m_QuestionID = entries[global::KnowledgeIsPower.QuestionImportConfiguration._QuestionID];
			question.m_QuestionTextID = entries[global::KnowledgeIsPower.QuestionImportConfiguration._QuestionTextIndex].Replace("amp;", string.Empty);
			global::System.Collections.Generic.List<string> answerIDs = new global::System.Collections.Generic.List<string>();
			answerIDs.Add(entries[global::KnowledgeIsPower.QuestionImportConfiguration._TriviaAnswerAIndex].Replace("amp;", string.Empty));
			answerIDs.Add(entries[global::KnowledgeIsPower.QuestionImportConfiguration._TriviaAnswerBIndex].Replace("amp;", string.Empty));
			answerIDs.Add(entries[global::KnowledgeIsPower.QuestionImportConfiguration._TriviaAnswerCIndex].Replace("amp;", string.Empty));
			answerIDs.Add(entries[global::KnowledgeIsPower.QuestionImportConfiguration._TriviaAnswerDIndex].Replace("amp;", string.Empty));
			global::KnowledgeIsPower.QuestionSet.Question.QuestionDifficulty difficulty = global::KnowledgeIsPower.QuestionSet.Question.QuestionDifficulty.kNormal;
			string expertFlag = entries[global::KnowledgeIsPower.QuestionImportConfiguration._TriviaExpertFlag];
			if (expertFlag != null)
			{
				if (string.Equals(expertFlag, "EXPERT"))
				{
					difficulty = global::KnowledgeIsPower.QuestionSet.Question.QuestionDifficulty.kExpert;
				}
				else if (string.Equals(expertFlag, "NORMAL"))
				{
					difficulty = global::KnowledgeIsPower.QuestionSet.Question.QuestionDifficulty.kNormal;
				}
				else if (string.Equals(expertFlag, "EASY"))
				{
					difficulty = global::KnowledgeIsPower.QuestionSet.Question.QuestionDifficulty.kEasy;
				}
				else
				{
					difficulty = global::KnowledgeIsPower.QuestionSet.Question.QuestionDifficulty.kNormal;
				}
			}
			question.Difficulty = difficulty; // KIP-VERIFY: original stored m_Difficulty directly (inlined Difficulty setter); value 1 for unknown flag decoded from the Equals chain
			question.m_ImageFileName = entries[global::KnowledgeIsPower.QuestionImportConfiguration._TriviaPictureIndex];
			question.m_ImageAspectRatio = (string.Equals(entries[global::KnowledgeIsPower.QuestionImportConfiguration._TriviaPictureAspectRatioIndex], "Portrait") ? global::KnowledgeIsPower.MultiTextTriviaQuestionSet.MultiTextTriviaQuestion.ImageAspectRatio.kPortrait : global::KnowledgeIsPower.MultiTextTriviaQuestionSet.MultiTextTriviaQuestion.ImageAspectRatio.kLandscape);
			for (int i = 0; i < answerIDs.Count; i++)
			{
				global::KnowledgeIsPower.MultiTextTriviaQuestionSet.MultiTextTriviaAnswer answer = new global::KnowledgeIsPower.MultiTextTriviaQuestionSet.MultiTextTriviaAnswer();
				answer.m_TextAnswerID = answerIDs[i];
				answer.m_IsCorrect = i == 0;
				textAnswers.Add(answer);
			}
			question.m_TextAnswers = textAnswers;
			question.m_QuestionClueID = entries[global::KnowledgeIsPower.QuestionImportConfiguration._DisplayCategoryIndex].Replace("amp;", string.Empty);
			string followOn = entries[global::KnowledgeIsPower.QuestionImportConfiguration._TriviaFollowOnCategoriesIndex].Replace("amp;", string.Empty);
			if (followOn != null && followOn.Length != 0)
			{
				string[] followOnCategories = global::System.Text.RegularExpressions.Regex.Split(followOn, global::System.Text.RegularExpressions.Regex.Escape("|~|"));
				for (int j = 0; j < followOnCategories.Length; j++)
				{
					question.m_FollowOnCategoryNames.Add(followOnCategories[j]);
				}
			}
			global::KnowledgeIsPower.MultiTextTriviaQuestionSet questionSet = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.QuestionManager>.Instance.GetQuestionSet(global::KnowledgeIsPower.Round.RoundType.kTrivia) as global::KnowledgeIsPower.MultiTextTriviaQuestionSet;
			questionSet.AddQuestion(question);
			tiers = new global::System.Collections.Generic.List<string>();
			for (int k = 0; k < 8; k++)
			{
				string tier = entries[global::KnowledgeIsPower.QuestionImportConfiguration._CategoryT1Index + k];
				if (!string.IsNullOrEmpty(tier))
				{
					tiers.Add(tier);
				}
			}
			if (tiers.Count != 0)
			{
				questionSet.AddQuestionToKnowledgeHub(question, ref tiers);
			}
			string metaCategories = entries[global::KnowledgeIsPower.QuestionImportConfiguration._TriviaMetaCategoriesIndex].Replace("amp;", string.Empty);
			if (metaCategories != null && metaCategories.Length != 0)
			{
				string[] metaCategoryNames = global::System.Text.RegularExpressions.Regex.Split(metaCategories, global::System.Text.RegularExpressions.Regex.Escape("|~|"));
				global::System.Collections.Generic.List<string> metaCategoryList = new global::System.Collections.Generic.List<string>();
				for (int l = 0; l < metaCategoryNames.Length; l++)
				{
					if (!metaCategoryList.Contains(metaCategoryNames[l]))
					{
						metaCategoryList.Add(metaCategoryNames[l]);
					}
				}
				if (metaCategoryList.Count != 0)
				{
					questionSet.AddQuestionToMetaCategoryList(question, metaCategoryList);
				}
			}
		}

		private void ImportGuesstimateQuestion(string[] entries)
		{
			global::KnowledgeIsPower.GuesstimateQuestionSet.GuesstimateQuestion question = new global::KnowledgeIsPower.GuesstimateQuestionSet.GuesstimateQuestion();
			question.m_QuestionID = entries[global::KnowledgeIsPower.QuestionImportConfiguration._QuestionID];
			question.m_QuestionTextID = entries[global::KnowledgeIsPower.QuestionImportConfiguration._QuestionTextIndex];
			question.m_CorrectValue = entries[global::KnowledgeIsPower.QuestionImportConfiguration._GuesstimateCorrectIndex];
			question.m_MinValue = entries[global::KnowledgeIsPower.QuestionImportConfiguration._GuesstimateMinValueIndex];
			question.m_MaxValue = entries[global::KnowledgeIsPower.QuestionImportConfiguration._GuesstimateMaxValueIndex];
			question.m_Interval = entries[global::KnowledgeIsPower.QuestionImportConfiguration._GuesstimateIntervalIndex];
			question.m_Unit = entries[global::KnowledgeIsPower.QuestionImportConfiguration._GuesstimateUnitIndex];
			global::KnowledgeIsPower.GuesstimateQuestionSet questionSet = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.QuestionManager>.Instance.GetQuestionSet(global::KnowledgeIsPower.Round.RoundType.kGuesstimate) as global::KnowledgeIsPower.GuesstimateQuestionSet;
			questionSet.AddQuestion(question);
		}

		private void ImportMultiTextSortingQuestion(string[] entries)
		{
			global::KnowledgeIsPower.MultiTextSortingQuestionSet.MultiTextSortingQuestion question = new global::KnowledgeIsPower.MultiTextSortingQuestionSet.MultiTextSortingQuestion();
			question.m_QuestionID = entries[global::KnowledgeIsPower.QuestionImportConfiguration._QuestionID];
			question.m_QuestionTextID = entries[global::KnowledgeIsPower.QuestionImportConfiguration._QuestionTextIndex];
			global::KnowledgeIsPower.MultiTextSortingQuestionSet.MultiTextSortingAnswers leftAnswers = new global::KnowledgeIsPower.MultiTextSortingQuestionSet.MultiTextSortingAnswers();
			leftAnswers.m_ContentDescription = entries[global::KnowledgeIsPower.QuestionImportConfiguration._SortingLeftColumnTitle].Replace("amp;", string.Empty);
			string[] leftContent = global::System.Text.RegularExpressions.Regex.Split(entries[global::KnowledgeIsPower.QuestionImportConfiguration._SortingLeftColumn], global::System.Text.RegularExpressions.Regex.Escape("|~|"));
			for (int i = 0; i < leftContent.Length; i++)
			{
				leftAnswers.m_Content.Add(leftContent[i]);
			}
			question.m_TextAnswers.Add(leftAnswers);
			global::KnowledgeIsPower.MultiTextSortingQuestionSet.MultiTextSortingAnswers rightAnswers = new global::KnowledgeIsPower.MultiTextSortingQuestionSet.MultiTextSortingAnswers();
			rightAnswers.m_ContentDescription = entries[global::KnowledgeIsPower.QuestionImportConfiguration._SortingRightColumnTitle].Replace("amp;", string.Empty);
			string[] rightContent = global::System.Text.RegularExpressions.Regex.Split(entries[global::KnowledgeIsPower.QuestionImportConfiguration._SortingRightColumn], global::System.Text.RegularExpressions.Regex.Escape("|~|"));
			for (int j = 0; j < rightContent.Length; j++)
			{
				rightAnswers.m_Content.Add(rightContent[j]);
			}
			question.m_TextAnswers.Add(rightAnswers);
			global::KnowledgeIsPower.MultiTextSortingQuestionSet questionSet = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.QuestionManager>.Instance.GetQuestionSet(global::KnowledgeIsPower.Round.RoundType.kSorting) as global::KnowledgeIsPower.MultiTextSortingQuestionSet;
			questionSet.AddQuestion(question);
		}

		private void ImportLinkingQuestion(string[] entries)
		{
			global::KnowledgeIsPower.LinkingQuestionSet.LinkingQuestion question = new global::KnowledgeIsPower.LinkingQuestionSet.LinkingQuestion();
			question.m_QuestionID = entries[global::KnowledgeIsPower.QuestionImportConfiguration._QuestionID];
			question.m_QuestionTextID = entries[global::KnowledgeIsPower.QuestionImportConfiguration._QuestionTextIndex];
			global::KnowledgeIsPower.LinkingQuestionSet.LinkingAnswers leftAnswers = new global::KnowledgeIsPower.LinkingQuestionSet.LinkingAnswers();
			leftAnswers.m_ContentDescription = "Left Side";
			string[] leftContent = global::System.Text.RegularExpressions.Regex.Split(entries[global::KnowledgeIsPower.QuestionImportConfiguration._LinkingLeftColumn], global::System.Text.RegularExpressions.Regex.Escape("|~|"));
			for (int i = 0; i < leftContent.Length; i++)
			{
				leftAnswers.m_Content.Add(leftContent[i]);
			}
			question.m_TextAnswers.Add(leftAnswers);
			global::KnowledgeIsPower.LinkingQuestionSet.LinkingAnswers rightAnswers = new global::KnowledgeIsPower.LinkingQuestionSet.LinkingAnswers();
			rightAnswers.m_ContentDescription = "Right Side";
			string[] rightContent = global::System.Text.RegularExpressions.Regex.Split(entries[global::KnowledgeIsPower.QuestionImportConfiguration._LinkingRightColumn], global::System.Text.RegularExpressions.Regex.Escape("|~|"));
			for (int j = 0; j < rightContent.Length; j++)
			{
				rightAnswers.m_Content.Add(rightContent[j]);
			}
			question.m_TextAnswers.Add(rightAnswers);
			global::KnowledgeIsPower.LinkingQuestionSet questionSet = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.QuestionManager>.Instance.GetQuestionSet(global::KnowledgeIsPower.Round.RoundType.kLinking) as global::KnowledgeIsPower.LinkingQuestionSet;
			questionSet.AddQuestion(question);
		}

		private void ImportFinalRoundQuestion(string[] entries)
		{
			global::KnowledgeIsPower.FinalRoundQuestionSet.FinalRoundQuestion question = new global::KnowledgeIsPower.FinalRoundQuestionSet.FinalRoundQuestion();
			global::System.Collections.Generic.List<global::KnowledgeIsPower.FinalRoundQuestionSet.FinalRoundAnswer> textAnswers = new global::System.Collections.Generic.List<global::KnowledgeIsPower.FinalRoundQuestionSet.FinalRoundAnswer>();
			question.m_QuestionID = entries[global::KnowledgeIsPower.QuestionImportConfiguration._QuestionID];
			question.m_QuestionTextID = entries[global::KnowledgeIsPower.QuestionImportConfiguration._QuestionTextIndex].Replace("amp;", string.Empty);
			global::System.Collections.Generic.List<string> answerIDs = new global::System.Collections.Generic.List<string>();
			answerIDs.Add(entries[global::KnowledgeIsPower.QuestionImportConfiguration._FinalRoundAnswerAIndex].Replace("amp;", string.Empty));
			answerIDs.Add(entries[global::KnowledgeIsPower.QuestionImportConfiguration._FinalRoundAnswerBIndex].Replace("amp;", string.Empty));
			answerIDs.Add(entries[global::KnowledgeIsPower.QuestionImportConfiguration._FinalRoundAnswerCIndex].Replace("amp;", string.Empty));
			answerIDs.Add(entries[global::KnowledgeIsPower.QuestionImportConfiguration._FinalRoundAnswerDIndex].Replace("amp;", string.Empty));
			for (int i = 0; i < answerIDs.Count; i++)
			{
				global::KnowledgeIsPower.FinalRoundQuestionSet.FinalRoundAnswer answer = new global::KnowledgeIsPower.FinalRoundQuestionSet.FinalRoundAnswer();
				answer.m_TextAnswerID = answerIDs[i];
				answer.m_IsCorrect = i == 0;
				textAnswers.Add(answer);
			}
			question.m_TextAnswers = textAnswers;
			global::KnowledgeIsPower.FinalRoundQuestionSet questionSet = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.QuestionManager>.Instance.GetQuestionSet(global::KnowledgeIsPower.Round.RoundType.kFinalRound) as global::KnowledgeIsPower.FinalRoundQuestionSet;
			questionSet.AddQuestion(question);
		}

		private void LoadCuratedTriviaQuestionData(string filename)
		{
			global::UnityEngine.TextAsset textAsset = global::UnityEngine.Resources.Load<global::UnityEngine.TextAsset>(filename);
			if (textAsset != null)
			{
				char[] lineSeparator = new char[2] { '\r', '\n' };
				char[] columnSeparator = new char[1] { '\t' };
				string[] lines = textAsset.text.Split(lineSeparator, global::System.StringSplitOptions.RemoveEmptyEntries);
				for (int i = 0; i < lines.Length; i++)
				{
					string[] entries = lines[i].Split(columnSeparator);
					ImportCuratedQuestion(entries);
				}
			}
		}

		private void ImportCuratedQuestion(string[] entries)
		{
			global::KnowledgeIsPower.MultiTextTriviaQuestionSet.CuratedQuestion curatedQuestion = new global::KnowledgeIsPower.MultiTextTriviaQuestionSet.CuratedQuestion();
			curatedQuestion.m_CuratedQuestionID = entries[global::KnowledgeIsPower.QuestionImportConfiguration._CuratedQuestionID];
			curatedQuestion.m_SourceQuestionID = entries[global::KnowledgeIsPower.QuestionImportConfiguration._CuratedSourceQuestionID];
			curatedQuestion.m_CuratedCategoryName = entries[global::KnowledgeIsPower.QuestionImportConfiguration._CuratedCategoryIndex];
			curatedQuestion.m_CuratedFollowOnQuestionIDs.Add(entries[global::KnowledgeIsPower.QuestionImportConfiguration._CuratedFollowOnID1]);
			curatedQuestion.m_CuratedFollowOnQuestionIDs.Add(entries[global::KnowledgeIsPower.QuestionImportConfiguration._CuratedFollowOnID2]);
			curatedQuestion.m_CuratedFollowOnQuestionIDs.Add(entries[global::KnowledgeIsPower.QuestionImportConfiguration._CuratedFollowOnID3]);
			curatedQuestion.m_CuratedFollowOnQuestionIDs.Add(entries[global::KnowledgeIsPower.QuestionImportConfiguration._CuratedFollowOnID4]);
			if (!int.TryParse(entries[global::KnowledgeIsPower.QuestionImportConfiguration._CuratedSetIndex], out curatedQuestion.m_Set))
			{
				curatedQuestion.m_Set = 0;
			}
			if (!int.TryParse(entries[global::KnowledgeIsPower.QuestionImportConfiguration._CuratedTierIndex], out curatedQuestion.m_Tier))
			{
				curatedQuestion.m_Tier = 0;
			}
			global::KnowledgeIsPower.MultiTextTriviaQuestionSet questionSet = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.QuestionManager>.Instance.GetQuestionSet(global::KnowledgeIsPower.Round.RoundType.kTrivia) as global::KnowledgeIsPower.MultiTextTriviaQuestionSet;
			questionSet.AddCuratedQuestion(curatedQuestion);
		}
	}
}
