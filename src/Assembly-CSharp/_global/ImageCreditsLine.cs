// translated from IL2CPP pseudocode
[global::System.Serializable]
public class ImageCreditsLine : object, global::ICreditsLine
{
	public ImageCreditsLine()
	{

	}
	[global::Sirenix.Serialization.OdinSerializeAttribute]
	public global::UnityEngine.Sprite Sprite { get; set; }
	[global::Sirenix.Serialization.OdinSerializeAttribute]
	public float Width { get; set; }
	[global::Sirenix.Serialization.OdinSerializeAttribute]
	public float Height { get; set; }
	public global::CreditsType CreditsType
	{
		get
		{
			return CreditsType.Image;
		}
	}
}
