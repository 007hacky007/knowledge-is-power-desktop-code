// translated from IL2CPP pseudocode
public class InterfaceVersionMessage : global::JSONMessage, global::IValidatable
{
	public string InterfaceVersion;
	public InterfaceVersionMessage()
	{

	}
	public bool GetIsValid()
	{
		return InterfaceVersion != null;
	}
	protected override void MessageReset()
	{
		InterfaceVersion = null;
	}
}
