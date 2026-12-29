namespace KnowledgeIsPower
{
	public class FinalRoundScoreComparer : object, global::System.Collections.Generic.IComparer<global::KnowledgeIsPower.FinalRoundScore>
	{
		public FinalRoundScoreComparer() { }
		public int Compare(global::KnowledgeIsPower.FinalRoundScore x, global::KnowledgeIsPower.FinalRoundScore y)
		{
			if (x.SlotId < 0)
			{
				return 0;
			}
			if (y.SlotId < 0)
			{
				return -1;
			}
			if (!SortStep)
			{
				if (!(0f < x.Time && 0f < y.Time && float.IsInfinity(x.Time) && float.IsInfinity(y.Time)) // KIP-VERIFY: both-infinite tie check recovered from compare pair (<= -inf || inf <=) at 0xC1C74A path
					&& !(x.Time < 0f && y.Time < 0f && float.IsInfinity(x.Time) && float.IsInfinity(y.Time)))
				{
					int num = x.Time.CompareTo(y.Time);
					if (num != 0)
					{
						return num;
					}
				}
			}
			else
			{
				int num2 = y.Step.CompareTo(x.Step);
				if (x.Step != y.Step)
				{
					return num2;
				}
			}
			return x.SlotId.CompareTo(y.SlotId);
		}

		public bool SortStep { get; set; }
	}
}
