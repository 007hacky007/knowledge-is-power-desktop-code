// translated from IL2CPP pseudocode
[global::System.Serializable]
public class GestaltEventKIPWifiDirect : global::GestaltEventData
{
	public string event_type;
	public bool enabled;
	public GestaltEventKIPWifiDirect()
	{
		event_type = "KIPWifiDirect";
	}
	public override void Reset()
	{
		enabled = false;
	}
}
