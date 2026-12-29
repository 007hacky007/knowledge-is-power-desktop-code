namespace HutongGames.PlayMaker.Actions
{
	public class SetLayerRecursive_PM : global::HutongGames.PlayMaker.FsmStateAction
	{
		[global::HutongGames.PlayMaker.RequiredFieldAttribute]
		public global::HutongGames.PlayMaker.FsmOwnerDefault gameObject;
		public int layer;
		public bool renderersOnly;
		public SetLayerRecursive_PM()
		{

		}
		public override void Reset()
		{
			gameObject = null;
			layer = 0;
			renderersOnly = false;
		}
		public override void OnEnter()
		{
			DoSetLayer();
			Finish();
		}
		private void DoSetLayerRecursive(global::UnityEngine.GameObject go)
		{
			if (!renderersOnly || go.GetComponent<global::UnityEngine.Renderer>() != null)
			{
				go.layer = layer;
			}
			int childCount = go.transform.childCount;
			for (int i = 0; i < childCount; i++)
			{
				DoSetLayerRecursive(go.transform.GetChild(i).gameObject);
			}
		}
		private void DoSetLayer()
		{
			global::UnityEngine.GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(gameObject);
			if (ownerDefaultTarget != null)
			{
				DoSetLayerRecursive(ownerDefaultTarget);
			}
		}
	}
}
