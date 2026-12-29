// translated from IL2CPP pseudocode
public class ServerJoinedNotificationMessage : global::JSONMessage, global::IValidatable
{
	public ulong PSNID;
	public int NumClients;
	public ServerJoinedNotificationMessage()
	{

	}
	protected override void MessageReset()
	{
		PSNID = 0UL;
		NumClients = 0;
	}
	public bool GetIsValid()
	{
		return true;
	}
}
