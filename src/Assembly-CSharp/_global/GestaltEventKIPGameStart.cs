// translated from IL2CPP pseudocode
[global::System.Serializable]
public class GestaltEventKIPGameStart : global::GestaltEventData
{
	public string event_type;
	public int cumulative_different_devices;
	public int num_players;
	public bool wifi_direct_active;
	public GestaltEventKIPGameStart()
	{
		event_type = "GameStart";
	}
	public override void Reset()
	{
		wifi_direct_active = false;
		cumulative_different_devices = 0;
		num_players = 0;
	}
}
