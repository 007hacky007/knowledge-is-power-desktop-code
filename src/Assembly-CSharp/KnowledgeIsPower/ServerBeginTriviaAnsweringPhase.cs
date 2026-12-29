namespace KnowledgeIsPower
{
	[global::System.Serializable]
	public class ServerBeginTriviaAnsweringPhase : global::JSONMessage, global::IValidatable
	{
		public string QuestionID;
		public string QuestionText;
		public float QuestionDuration;
		public global::System.Collections.Generic.List<global::KnowledgeIsPower.ServerBeginTriviaAnsweringPhase.TriviaAnswer> Answers;
		public global::System.Collections.Generic.List<global::KnowledgeIsPower.ServerBeginTriviaAnsweringPhase.PowerPlayEffect> PowerPlays;
		public global::System.Collections.Generic.List<global::KnowledgeIsPower.PowerPlayMessages.PowerPlayPlayer> PowerPlayPlayers;
		public global::KnowledgeIsPower.Round.RoundType RoundType;
		public global::UnityEngine.Color BackgroundTint;
		public global::UnityEngine.Color PrimaryTint;
		public global::UnityEngine.Color SecondaryTint;

		public ServerBeginTriviaAnsweringPhase()
		{
			QuestionID = string.Empty;
			QuestionText = string.Empty;
			Answers = new global::System.Collections.Generic.List<global::KnowledgeIsPower.ServerBeginTriviaAnsweringPhase.TriviaAnswer>(4);
			PowerPlays = new global::System.Collections.Generic.List<global::KnowledgeIsPower.ServerBeginTriviaAnsweringPhase.PowerPlayEffect>(3);
			PowerPlayPlayers = new global::System.Collections.Generic.List<global::KnowledgeIsPower.PowerPlayMessages.PowerPlayPlayer>();
			RoundType = (global::KnowledgeIsPower.Round.RoundType)(-1);
			BackgroundTint = new global::UnityEngine.Color(0f, 0f, 0f, 1f);
			PrimaryTint = new global::UnityEngine.Color(0f, 0f, 0f, 1f);
			SecondaryTint = new global::UnityEngine.Color(0f, 0f, 0f, 1f);
			TypeString = GetType().ToString(); // KIP-VERIFY: original called Object.GetType then virtual slot 3 (ToString) on the result
		}

		public bool GetIsValid()
		{
			for (int i = 0; i < PowerPlayPlayers.Count; i++)
			{
				if (!PowerPlayPlayers[i].GetIsValid())
				{
					return false;
				}
			}
			if (!string.Equals(QuestionID, string.Empty) && !string.Equals(QuestionText, string.Empty) && QuestionDuration > 0f && Answers.Count > 0)
			{
				return RoundType != (global::KnowledgeIsPower.Round.RoundType)(-1);
			}
			return false;
		}

		protected override void MessageReset()
		{
			QuestionID = string.Empty;
			QuestionText = string.Empty;
			QuestionDuration = 0f;
			RoundType = (global::KnowledgeIsPower.Round.RoundType)(-1);
			for (int i = 0; i < Answers.Count; i++)
			{
				global::KnowledgeIsPower.TriviaMessages.ReturnMember(Answers[i]);
			}
			Answers.Clear();
			for (int j = 0; j < PowerPlays.Count; j++)
			{
				global::KnowledgeIsPower.TriviaMessages.ReturnMember(PowerPlays[j]);
			}
			PowerPlays.Clear();
			for (int k = 0; k < PowerPlayPlayers.Count; k++)
			{
				global::KnowledgeIsPower.PowerPlayMessages.ReturnMember(PowerPlayPlayers[k]);
			}
			PowerPlayPlayers.Clear();
			BackgroundTint = new global::UnityEngine.Color(0f, 0f, 0f, 1f);
			PrimaryTint = new global::UnityEngine.Color(0f, 0f, 0f, 1f);
			SecondaryTint = new global::UnityEngine.Color(0f, 0f, 0f, 1f);
		}

		[global::System.Serializable]
		public class TriviaAnswer : object, global::Wish.Core.IPoolItem
		{
			public int DisplayIndex;
			public string DisplayText;
			public bool IsCorrect;

			public TriviaAnswer()
			{
				DisplayIndex = -1;
				DisplayText = string.Empty;
			}

			public void Reset()
			{
				DisplayIndex = -1;
				DisplayText = string.Empty;
				IsCorrect = false;
			}
		}

		[global::System.Serializable]
		public class PowerPlayEffect : object, global::Wish.Core.IPoolItem
		{
			public global::KnowledgeIsPower.PowerPlay.PowerType PowerType;
			public int Count;
			public global::System.Collections.Generic.List<int> Culprits;

			public PowerPlayEffect()
			{
				PowerType = global::KnowledgeIsPower.PowerPlay.PowerType.kInvalid;
				Culprits = new global::System.Collections.Generic.List<int>();
			}

			public void Reset()
			{
				PowerType = global::KnowledgeIsPower.PowerPlay.PowerType.kInvalid;
				Count = 0;
				Culprits.Clear();
			}
		}
	}
}
