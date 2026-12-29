namespace KnowledgeIsPower
{
	public class GetWishCamera : global::HutongGames.PlayMaker.FsmStateAction
	{
		[global::HutongGames.PlayMaker.RequiredFieldAttribute]
		public global::HutongGames.PlayMaker.FsmGameObject m_cameraVariable;
		public global::KnowledgeIsPower.CameraType m_cameraType;
		public GetWishCamera() { }
		public override void OnEnter()
		{
			m_cameraVariable.Value = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.CameraManager>.Instance.GetCamera(m_cameraType).gameObject; // KIP-VERIFY: original inlined ContainsKey ? get_Item : null on the private dictionary; assumed CameraManager.GetCamera
			Finish();
		}
	}
}
