namespace HutongGames.PlayMaker.Actions
{
	public class StepFloatPM : global::HutongGames.PlayMaker.FsmStateAction
	{
		[global::HutongGames.PlayMaker.RequiredFieldAttribute]
		public global::HutongGames.PlayMaker.FsmFloat floater;
		[global::HutongGames.PlayMaker.RequiredFieldAttribute]
		public global::HutongGames.PlayMaker.FsmFloat multiplyBy;
		[global::HutongGames.PlayMaker.RequiredFieldAttribute]
		public global::HutongGames.PlayMaker.FsmFloat divideBy;
		public bool everyFrame;
		public StepFloatPM() { }
		public override void Reset()
		{
			floater = null;
			multiplyBy = null;
			divideBy = null;
			everyFrame = false;
		}
		public override void OnEnter()
		{
			floater.Value *= multiplyBy.Value;
			floater.Value = global::UnityEngine.Mathf.Floor(floater.Value);
			floater.Value /= divideBy.Value;
			if (!everyFrame)
			{
				Finish();
			}
		}
		public override void OnUpdate()
		{
			floater.Value *= multiplyBy.Value;
			floater.Value = global::UnityEngine.Mathf.Floor(floater.Value);
			floater.Value /= divideBy.Value;
		}
	}
}
