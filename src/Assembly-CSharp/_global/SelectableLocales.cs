// translated from IL2CPP pseudocode
public class SelectableLocales : global::UnityEngine.ScriptableObject
{
	[global::UnityEngine.SerializeField]
	private global::System.Collections.Generic.List<global::LocaleData> m_localeData;
	public SelectableLocales()
	{

	}
	public global::System.Collections.Generic.List<global::LocaleData> LocaleData
	{
		get
		{
			return m_localeData;
		}
		set
		{
			m_localeData = value;
		}
	}
}
