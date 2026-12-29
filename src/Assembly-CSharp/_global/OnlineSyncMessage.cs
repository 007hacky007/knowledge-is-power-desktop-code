// translated from IL2CPP pseudocode
public class OnlineSyncMessage : global::JSONMessage, global::IValidatable
{
	public int GateType;
	public OnlineSyncMessage()
	{

	}
	protected override void MessageReset()
	{
		GateType = 0;
	}
	public bool GetIsValid()
	{
		return GateType != 0;
	}
}
