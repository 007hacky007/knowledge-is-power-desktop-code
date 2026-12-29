namespace KnowledgeIsPower
{
	[global::System.Serializable]
	public class ClientTriviaAnswer : global::JSONMessage, global::IValidatable
	{
		public int ChosenAnswerDisplayIndex;
		public float AnswerTime;
		public int NumBombsExploded;
		public bool PaintCleared;
		public bool IceCleared;
		public int NumWrongAnswers;
		public int TotalPaintLayersPerAnswer;
		public int PaintLayersClearedAnswer0;
		public int PaintLayersClearedAnswer1;
		public int PaintLayersClearedAnswer2;
		public int PaintLayersClearedAnswer3;
		public int TotalIceLayersPerAnswer;
		public int IceLayersClearedAnswer0;
		public int IceLayersClearedAnswer1;
		public int IceLayersClearedAnswer2;
		public int IceLayersClearedAnswer3;
		public ClientTriviaAnswer()
		{
			ChosenAnswerDisplayIndex = -1;
			NumBombsExploded = -1;
			NumWrongAnswers = -1;
			TypeString = GetType().ToString(); // KIP-VERIFY: original called Object.GetType then virtual slot 3 (ToString) on the result
		}
		public bool GetIsValid()
		{
			return ChosenAnswerDisplayIndex == -1 || (ChosenAnswerDisplayIndex >= 0 && AnswerTime > 0f) || NumBombsExploded == -1;
		}
		protected override void MessageReset()
		{
			ChosenAnswerDisplayIndex = -1;
			AnswerTime = 0f;
			NumBombsExploded = -1;
			PaintCleared = false;
			IceCleared = false;
			NumWrongAnswers = -1;
			TotalPaintLayersPerAnswer = 0;
			PaintLayersClearedAnswer0 = 0;
			PaintLayersClearedAnswer1 = 0;
			PaintLayersClearedAnswer2 = 0;
			PaintLayersClearedAnswer3 = 0;
			TotalIceLayersPerAnswer = 0;
			IceLayersClearedAnswer0 = 0;
			IceLayersClearedAnswer1 = 0;
			IceLayersClearedAnswer2 = 0;
			IceLayersClearedAnswer3 = 0;
		}
	}
}
