// translated from IL2CPP pseudocode
public class CancelContentSendMessage : global::JSONMessage, global::IValidatable
{
	public int TransferID;
	public CancelContentSendMessage()
	{
		TransferID = -1;
	}
	public bool GetIsValid()
	{
		return -1 < TransferID;
	}
	protected override void MessageReset()
	{
		TransferID = -1;
	}
}
