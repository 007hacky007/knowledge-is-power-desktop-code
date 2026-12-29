// translated from IL2CPP pseudocode
[global::System.Serializable]
public class GestaltEventKIPTutorial : global::GestaltEventData
{
	public string event_type;
	public float page_0_view_length;
	public float page_1_view_length;
	public float page_2_view_length;
	public float page_3_view_length;
	public bool tutorial_manually_invoked;
	public GestaltEventKIPTutorial()
	{
		event_type = "KIPTutorial";
	}
	public override void Reset()
	{
		page_0_view_length = 0f;
		page_1_view_length = 0f;
		page_2_view_length = 0f;
		page_3_view_length = 0f;
		tutorial_manually_invoked = false;
	}
}
