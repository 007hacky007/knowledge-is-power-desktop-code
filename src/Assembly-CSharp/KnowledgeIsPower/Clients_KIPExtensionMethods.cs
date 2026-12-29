namespace KnowledgeIsPower
{
	public static class Clients_KIPExtensionMethods : object
	{
		public static global::KnowledgeIsPower.KIPClient GetKIPClient(global::Wish.PG.IClients clients, string uid)
		{
			return global::Wish.PG.IClients_ExtensionMethods.GetClient(clients, uid) as global::KnowledgeIsPower.KIPClient;
		}

		public static global::KnowledgeIsPower.KIPClient GetNthKIPClient(global::Wish.PG.IClients clients, int n)
		{
			return clients.GetNthClient(n) as global::KnowledgeIsPower.KIPClient;
		}

		public static global::KnowledgeIsPower.KIPClient GetKipClientFromSlot(global::Wish.PG.IClients clients, int slotId)
		{
			return global::Wish.PG.IClients_ExtensionMethods.GetClientFromSlot(clients, slotId) as global::KnowledgeIsPower.KIPClient;
		}
	}
}
