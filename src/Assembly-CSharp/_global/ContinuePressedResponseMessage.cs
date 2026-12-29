// translated from IL2CPP pseudocode
public class ContinuePressedResponseMessage : global::JSONMessage, global::IValidatable
{
	public global::ResponseType Response;
	public ContinuePressedResponseMessage()
	{

	}
	public bool GetIsValid()
	{
		return Response == ResponseType.ContinuePressed;
	}
	protected override void MessageReset()
	{
		Response = ResponseType.NotSet;
	}
}
