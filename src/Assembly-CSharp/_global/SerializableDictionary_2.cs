using System.Collections.Generic;
using System.Linq;
[global::System.Serializable]
public class SerializableDictionary<TKey, TValue> : object, global::UnityEngine.ISerializationCallbackReceiver
{
	private global::System.Collections.Generic.Dictionary<TKey, TValue> dictionary;
	[global::UnityEngine.SerializeField]
	private global::System.Collections.Generic.List<TKey> keys;
	[global::UnityEngine.SerializeField]
	private global::System.Collections.Generic.List<TValue> values;
	public SerializableDictionary()
	{
		dictionary = new Dictionary<TKey, TValue>();
		keys = new List<TKey>();
		values = new List<TValue>();
	}

	public void OnBeforeSerialize()
	{
		keys.Clear();
		values.Clear();
		for (int i = 0; i < Count; i++)
		{
			KeyValuePair<TKey, TValue> kv = dictionary.ElementAt(i);
			keys.Add(kv.Key);
			values.Add(kv.Value);
		}
	}

	public void OnAfterDeserialize()
	{
		dictionary = new Dictionary<TKey, TValue>();
		int count = keys.Count;
		if (keys.Count != values.Count)
		{
			throw new global::System.Exception(string.Format("there are {0} keys and {1} values after deserialization. Make sure that both key and value types are serializable.", keys.Count, values.Count));
		}
		for (int i = 0; i < count; i++)
		{
			Add(keys[i], values[i]);
		}
	}

	public void Add(TKey key, TValue value) { ((IDictionary<TKey, TValue>)dictionary).Add(key, value); }
	public bool ContainsKey(TKey key) { return ((IDictionary<TKey, TValue>)dictionary).ContainsKey(key); }
	public bool Remove(TKey key) { return ((IDictionary<TKey, TValue>)dictionary).Remove(key); }
	public bool TryGetValue(TKey key, out TValue value) { return ((IDictionary<TKey, TValue>)dictionary).TryGetValue(key, out value); }
	public void Add(global::System.Collections.Generic.KeyValuePair<TKey, TValue> item) { ((ICollection<KeyValuePair<TKey, TValue>>)dictionary).Add(item); }
	public void Clear() { ((ICollection<KeyValuePair<TKey, TValue>>)dictionary).Clear(); }
	public bool Contains(global::System.Collections.Generic.KeyValuePair<TKey, TValue> item) { return ((ICollection<KeyValuePair<TKey, TValue>>)dictionary).Contains(item); }
	public void CopyTo(global::System.Collections.Generic.KeyValuePair<TKey, TValue>[] array, int arrayIndex) { ((ICollection<KeyValuePair<TKey, TValue>>)dictionary).CopyTo(array, arrayIndex); }
	public bool Remove(global::System.Collections.Generic.KeyValuePair<TKey, TValue> item) { return ((ICollection<KeyValuePair<TKey, TValue>>)dictionary).Remove(item); }
	public global::System.Collections.Generic.IEnumerator<global::System.Collections.Generic.KeyValuePair<TKey, TValue>> GetEnumerator() { return ((IEnumerable<KeyValuePair<TKey, TValue>>)dictionary).GetEnumerator(); }
	public global::System.Collections.Generic.ICollection<TKey> Keys { get { return ((IDictionary<TKey, TValue>)dictionary).Keys; } }
	public global::System.Collections.Generic.ICollection<TValue> Values { get { return ((IDictionary<TKey, TValue>)dictionary).Values; } }
	public int Count { get { return ((ICollection<KeyValuePair<TKey, TValue>>)dictionary).Count; } }
	public bool IsReadOnly { get { return ((ICollection<KeyValuePair<TKey, TValue>>)dictionary).IsReadOnly; } }
	public TValue this[TKey key] { get { return ((IDictionary<TKey, TValue>)dictionary)[key]; } set { ((IDictionary<TKey, TValue>)dictionary)[key] = value; } }
}
