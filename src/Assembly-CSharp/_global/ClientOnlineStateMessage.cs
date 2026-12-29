// translated from IL2CPP pseudocode
public class ClientOnlineStateMessage : global::JSONMessage, global::IValidatable
{
	public bool IsOnline;
	public ClientOnlineStateMessage()
	{

	}
	public bool GetIsValid()
	{
		return true;
	}
	protected override void MessageReset()
	{
		IsOnline = true;
	}
}
