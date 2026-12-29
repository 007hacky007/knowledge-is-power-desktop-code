// PS4 native layer replaced by a managed no-op stand-in (desktop port).
namespace Wish.Core
{
	public class PS4IDCache : object
	{
		private global::System.Collections.Generic.List<global::Wish.Core.PS4IDCache.IDMapping> m_mappings;
		private int m_maxMappings;
		private global::Wish.Core.TypeFactory m_factory;
		public const ulong defaultTimeToLiveSec = 14400UL;
		public PS4IDCache(int maxMappings) { }
		private global::Wish.Core.PS4IDCache.IDMapping TryFindMapping(ulong npAccountId) { return default; }
		private void RecycleMappings(int maxMappings) { }
		public void AddOrUpdateMapping(ulong npAccountId, string npOnlineId, ulong timeToLiveSec = 14400UL) { }
		public string TryGetOnlineID(ulong accountID) { return default; }
		public global::System.Nullable<ulong> TryGetAccountID(string onlineID) { return default; }
		public bool GetHaveAnyMappingsExpired(global::System.DateTime expiryTime) { return default; }
		private static int CompareMappingExpiryTimes(global::Wish.Core.PS4IDCache.IDMapping a, global::Wish.Core.PS4IDCache.IDMapping b) { return default; }
		public void GetOldestMappingsAccountIDs(int numMappings, global::System.Collections.Generic.List<ulong> outAccountIDs) { }
		public void DEBUG_Log() { }

		private class IDMapping : object, global::Wish.Core.IPoolItem
		{
			public ulong npAccountId;
			public string npOnlineId;
			public global::System.DateTime expiryTime;
			public IDMapping() { }
			public void Reset() { }
		}
	}
}
