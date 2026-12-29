namespace KnowledgeIsPower
{
	public struct FinalRoundScore
	{
		public void Reset()
		{
			PreviousStep = -1;
			Step = -1;
			SlotId = -1;
			Time = 0f;
			InDanger = false;
			StartingPosition = 0;
			PlayerId = null;
			AvatarId = null;
			Winner = false;
		}
		public int PreviousStep { get; set; }
		public int Step { get; set; }
		public float Time { get; set; }
		public string PlayerId { get; set; }
		public string AvatarId { get; set; }
		public bool Winner { get; set; }
		public int SlotId { get; set; }
		public bool InDanger { get; set; }
		public int StartingPosition { get; set; }
		public bool IsValid
		{
			get
			{
				return -1 < SlotId;
			}
		}
	}
}
