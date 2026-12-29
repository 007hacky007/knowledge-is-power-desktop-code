namespace KnowledgeIsPower
{
	[global::System.Serializable]
	public class ServerBeginPowerPlayPhase : global::JSONMessage, global::IValidatable
	{
		public global::System.Collections.Generic.List<global::KnowledgeIsPower.PowerPlayMessages.PowerPlay> PowerPlays;
		public global::System.Collections.Generic.List<global::KnowledgeIsPower.PowerPlayMessages.PowerPlayPlayer> PowerPlayPlayers;
		public global::KnowledgeIsPower.Round.RoundType RoundType;
		public ServerBeginPowerPlayPhase()
		{
			PowerPlays = new global::System.Collections.Generic.List<global::KnowledgeIsPower.PowerPlayMessages.PowerPlay>();
			PowerPlayPlayers = new global::System.Collections.Generic.List<global::KnowledgeIsPower.PowerPlayMessages.PowerPlayPlayer>();
			RoundType = (global::KnowledgeIsPower.Round.RoundType)(-1);
			TypeString = GetType().ToString(); // KIP-VERIFY: original called Object.GetType then virtual slot 3 (ToString) on the result
		}

		public bool GetIsValid()
		{
			if (PowerPlayPlayers.Count > 0 && PowerPlays.Count > 0)
			{
				for (int i = 0; i < PowerPlayPlayers.Count; i++)
				{
					if (!PowerPlayPlayers[i].GetIsValid())
					{
						return false;
					}
				}
				for (int j = 0; j < PowerPlays.Count; j++)
				{
					if (PowerPlays[j].DisplayIndex == -1)
					{
						return false;
					}
				}
			}
			return RoundType != (global::KnowledgeIsPower.Round.RoundType)(-1);
		}

		protected override void MessageReset()
		{
			for (int i = 0; i < PowerPlays.Count; i++)
			{
				global::KnowledgeIsPower.PowerPlayMessages.ReturnMember(PowerPlays[i]);
			}
			PowerPlays.Clear();
			for (int j = 0; j < PowerPlayPlayers.Count; j++)
			{
				global::KnowledgeIsPower.PowerPlayMessages.ReturnMember(PowerPlayPlayers[j]);
			}
			PowerPlayPlayers.Clear();
			RoundType = (global::KnowledgeIsPower.Round.RoundType)(-1);
		}
	}
}
