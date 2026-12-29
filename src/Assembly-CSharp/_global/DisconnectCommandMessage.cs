// translated from IL2CPP pseudocode
public class DisconnectCommandMessage : global::JSONMessage, global::IValidatable
{
	public global::NetworkLibrary.eDisconnectDisplayMessage Msg;
	public DisconnectCommandMessage()
	{

	}
	public bool GetIsValid()
	{
		return true;
	}
}
