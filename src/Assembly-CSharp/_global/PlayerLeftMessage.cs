// translated from IL2CPP pseudocode
public class PlayerLeftMessage : global::JSONMessage, global::IValidatable
{
	public int PlayerID;
	public PlayerLeftMessage()
	{
		PlayerID = -1;
	}
	public bool GetIsValid()
	{
		return PlayerID != -1;
	}
	protected override void MessageReset()
	{
		PlayerID = -1;
	}
}
