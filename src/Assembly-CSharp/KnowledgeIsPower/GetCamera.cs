namespace KnowledgeIsPower
{
	public class GetCamera : global::HutongGames.PlayMaker.FsmStateAction
	{
		[global::HutongGames.PlayMaker.RequiredFieldAttribute]
		public global::HutongGames.PlayMaker.FsmGameObject m_cameraVariable;
		public global::KnowledgeIsPower.CameraType m_cameraType;
		public GetCamera() { }
		public override void OnEnter()
		{
			m_cameraVariable.Value = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.CameraManager>.Instance.GetCamera(m_cameraType).Camera.gameObject; // KIP-VERIFY: original did ContainsKey (result unused) then dictionary get_Item directly, then WishCamera.m_camera.gameObject; GetCamera wrapper is null-tolerant
			Finish();
		}
	}
}
