// translated from IL2CPP pseudocode
[global::System.Serializable]
public class TitleCreditsLine : object, global::ICreditsLine
{
	public TitleCreditsLine()
	{

	}
	[global::Sirenix.Serialization.OdinSerializeAttribute]
	public string Title { get; set; }
	public global::CreditsType CreditsType
	{
		get
		{
			return CreditsType.Title;
		}
	}
}
