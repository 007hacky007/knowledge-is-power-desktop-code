// translated from IL2CPP pseudocode
public class StartGameButtonPressedResponseMessage : global::JSONMessage, global::IValidatable
{
	public global::ResponseType Response;
	public StartGameButtonPressedResponseMessage()
	{

	}
	public bool GetIsValid()
	{
		return Response == ResponseType.StartButtonPressed;
	}
	protected override void MessageReset()
	{
		Response = ResponseType.NotSet;
	}
}
