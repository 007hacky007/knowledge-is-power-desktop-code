// translated from IL2CPP pseudocode
[global::System.Serializable]
public class GestaltEventKIPMenuClosed : global::GestaltEventData
{
	public string event_type;
	public int audio_volume_music;
	public int audio_volume_voice;
	public int audio_volume_sound_effects;
	public GestaltEventKIPMenuClosed()
	{
		event_type = "KIPMenuClosed";
	}
	public override void Reset()
	{
		audio_volume_music = 0;
		audio_volume_voice = 0;
		audio_volume_sound_effects = 0;
	}
}
