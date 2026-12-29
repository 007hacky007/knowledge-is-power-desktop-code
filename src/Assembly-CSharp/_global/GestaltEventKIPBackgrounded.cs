// translated from IL2CPP pseudocode
[global::System.Serializable]
public class GestaltEventKIPBackgrounded : global::GestaltEventData
{
	public string event_type;
	public bool is_backgrounded;
	public GestaltEventKIPBackgrounded()
	{
		event_type = "KIPBackgrounded";
	}
	public override void Reset()
	{
		is_backgrounded = false;
	}
}
