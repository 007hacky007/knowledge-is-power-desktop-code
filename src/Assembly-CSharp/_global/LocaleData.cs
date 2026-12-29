// translated from IL2CPP pseudocode
[global::System.Serializable]
public class LocaleData : object
{
	[global::UnityEngine.SerializeField]
	private global::Localisation.LocaleCode m_localeCode;
	[global::UnityEngine.SerializeField]
	private global::UnityEngine.Sprite m_localeImage;
	public LocaleData()
	{
		m_localeCode = Localisation.LocaleCode.en;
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
	public global::UnityEngine.Sprite LocaleImage
	{
		get
		{
			return m_localeImage;
		}
		set
		{
			m_localeImage = value;
		}
	}
}
