namespace KnowledgeIsPower
{
	[global::System.Serializable]
	public class StartingLocation : object
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform[] m_evenLocators;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform[] m_oddLocators;
		public StartingLocation() { }
		public global::UnityEngine.Transform GetTransformForSlot(int slotId)
		{
			int count = global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance.GetCount();
			global::UnityEngine.Transform[] array;
			if ((count & 1) == 0)
			{
				array = m_evenLocators;
			}
			else
			{
				array = m_oddLocators;
			}
			return array[slotId - count / 2 + (count + 1 - (count - 1) / 2 * 2)]; // KIP-VERIFY: index arithmetic recovered from inlined (n-1)&~1 pattern
		}
	}
}
