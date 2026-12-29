// translated from IL2CPP pseudocode
public class SelectableLocaleData : global::UnityEngine.MonoBehaviour
{
	[global::UnityEngine.SerializeField]
	private global::Localisation.LocaleCode m_localeCode;
	[global::UnityEngine.SerializeField]
	private global::UnityEngine.UI.Image m_localeImage;
	public SelectableLocaleData()
	{
		m_localeCode = Localisation.LocaleCode.en;
	}
	public global::UnityEngine.UI.Image LocaleImage
	{
		get
		{
			return m_localeImage;
		}
	}
	public global::Localisation.LocaleCode LocaleCode
	{
		get
		{
			return m_localeCode;
		}
		set
		{
			m_localeCode = value;
		}
	}
}
