// translated from IL2CPP pseudocode
[global::System.Serializable]
public class GestaltEventKIPCredits : global::GestaltEventData
{
	public string event_type;
	public float credits_view_length;
	public GestaltEventKIPCredits()
	{
		event_type = "KIPCredits";
	}
	public override void Reset()
	{
		credits_view_length = 0f;
	}
}
