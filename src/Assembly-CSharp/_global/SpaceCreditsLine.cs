// translated from IL2CPP pseudocode
[global::System.Serializable]
public class SpaceCreditsLine : object, global::ICreditsLine
{
	public SpaceCreditsLine()
	{

	}
	[global::Sirenix.Serialization.OdinSerializeAttribute]
	public int Space { get; set; }
	public global::CreditsType CreditsType
	{
		get
		{
			return CreditsType.EmptySpace;
		}
	}
}
