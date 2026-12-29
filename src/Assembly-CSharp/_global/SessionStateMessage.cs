// translated from IL2CPP pseudocode
public class SessionStateMessage : global::JSONMessage, global::IValidatable
{
	public int SessionID;
	public SessionStateMessage()
	{

	}
	public bool GetIsValid()
	{
		return 0 < SessionID;
	}
	protected override void MessageReset()
	{
		SessionID = 0;
	}
}
