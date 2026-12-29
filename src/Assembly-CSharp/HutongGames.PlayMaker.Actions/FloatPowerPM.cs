namespace HutongGames.PlayMaker.Actions
{
	public class FloatPowerPM : global::HutongGames.PlayMaker.FsmStateAction
	{
		[global::HutongGames.PlayMaker.RequiredFieldAttribute]
		public global::HutongGames.PlayMaker.FsmFloat result;
		[global::HutongGames.PlayMaker.RequiredFieldAttribute]
		public global::HutongGames.PlayMaker.FsmFloat first;
		[global::HutongGames.PlayMaker.RequiredFieldAttribute]
		public global::HutongGames.PlayMaker.FsmFloat power;
		public bool everyFrame;
		public FloatPowerPM() { }
		public override void Reset()
		{
			result = null;
			first = null;
			power = null;
			everyFrame = false;
		}
		public override void OnEnter()
		{
			result.Value = global::UnityEngine.Mathf.Pow(first.Value, power.Value); // KIP-VERIFY: libm thunk 0x10ae assumed pow
			if (!everyFrame)
			{
				Finish();
			}
		}
		public override void OnUpdate()
		{
			result.Value = global::UnityEngine.Mathf.Pow(first.Value, power.Value); // KIP-VERIFY: libm thunk 0x10ae assumed pow
		}
	}
}
