// translated from IL2CPP pseudocode
[global::System.Serializable]
public class SingleColumnCreditsLine : object, global::ICreditsLine
{
	public SingleColumnCreditsLine()
	{

	}
	[global::Sirenix.Serialization.OdinSerializeAttribute]
	public string Text { get; set; }
	public virtual global::CreditsType CreditsType
	{
		get
		{
			return CreditsType.SingleColumn;
		}
	}
}
