namespace HutongGames.PlayMaker.Actions
{
	public class GetPlayerUIDFromSlot : global::HutongGames.PlayMaker.FsmStateAction
	{
		public global::HutongGames.PlayMaker.FsmInt slot;
		public global::HutongGames.PlayMaker.FsmString playerUID;
		public GetPlayerUIDFromSlot() { }
		public override void OnEnter()
		{
			playerUID.Value = global::Wish.PG.IClients_ExtensionMethods.GetClientFromSlot(global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance, slot.Value).UID;
			Finish();
		}
	}
}
