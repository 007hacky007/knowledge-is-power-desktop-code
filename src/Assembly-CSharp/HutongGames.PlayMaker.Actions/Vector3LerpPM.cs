namespace HutongGames.PlayMaker.Actions
{
	public class Vector3LerpPM : global::HutongGames.PlayMaker.FsmStateAction
	{
		[global::HutongGames.PlayMaker.RequiredFieldAttribute]
		public global::HutongGames.PlayMaker.FsmVector3 fromVector;
		[global::HutongGames.PlayMaker.RequiredFieldAttribute]
		public global::HutongGames.PlayMaker.FsmVector3 toVector;
		[global::HutongGames.PlayMaker.RequiredFieldAttribute]
		public global::HutongGames.PlayMaker.FsmFloat amount;
		[global::HutongGames.PlayMaker.RequiredFieldAttribute]
		public bool x;
		[global::HutongGames.PlayMaker.RequiredFieldAttribute]
		public bool y;
		[global::HutongGames.PlayMaker.RequiredFieldAttribute]
		public bool z;
		[global::HutongGames.PlayMaker.RequiredFieldAttribute]
		public global::HutongGames.PlayMaker.FsmVector3 storeResult;
		public bool everyFrame;
		public Vector3LerpPM() { }
		public override void Reset()
		{
			fromVector = new global::HutongGames.PlayMaker.FsmVector3
			{
				UseVariable = true
			};
			toVector = new global::HutongGames.PlayMaker.FsmVector3
			{
				UseVariable = true
			};
			storeResult = null;
			everyFrame = true;
			z = true;
			x = true;
			y = true;
		}
		public override void OnEnter()
		{
			DoVector3Lerp();
			if (!everyFrame)
			{
				Finish();
			}
		}
		public override void OnUpdate()
		{
			DoVector3Lerp();
		}
		private void DoVector3Lerp()
		{
			if (x && y && z)
			{
				storeResult.Value = global::UnityEngine.Vector3.Lerp(fromVector.Value, toVector.Value, amount.Value);
				return;
			}
			global::UnityEngine.Vector3 value = fromVector.Value;
			if (x)
			{
				value.x = global::UnityEngine.Mathf.Lerp(fromVector.Value.x, toVector.Value.x, amount.Value);
			}
			if (y)
			{
				value.y = global::UnityEngine.Mathf.Lerp(fromVector.Value.y, toVector.Value.y, amount.Value);
			}
			if (z)
			{
				value.z = global::UnityEngine.Mathf.Lerp(fromVector.Value.z, toVector.Value.z, amount.Value);
			}
			storeResult.Value = value;
		}
	}
}
