// translated from IL2CPP pseudocode
[global::System.Serializable]
public class GestaltEvent : object
{
	public global::GestaltEventHeader header;
	public global::GestaltEventData data;
	public global::GestaltEventCustomData custom_data;
	public GestaltEvent()
	{
		header = new GestaltEventHeader();
	}
}
