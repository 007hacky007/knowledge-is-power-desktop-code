// translated from IL2CPP pseudocode
[global::System.Serializable]
public class TwoColumnsCreditsLine : object, global::ICreditsLine
{
	public TwoColumnsCreditsLine()
	{

	}
	[global::Sirenix.Serialization.OdinSerializeAttribute]
	public string Header { get; set; }
	[global::Sirenix.Serialization.OdinSerializeAttribute]
	public string Text { get; set; }
	public global::CreditsType CreditsType
	{
		get
		{
			return CreditsType.TwoColumns;
		}
	}
}
