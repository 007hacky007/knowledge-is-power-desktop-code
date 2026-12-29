// translated from IL2CPP pseudocode
public class OnlineCommentarySeedMessage : global::JSONMessage, global::IValidatable
{
	public int seed;
	public OnlineCommentarySeedMessage()
	{
		seed = 1;
	}
	protected override void MessageReset()
	{
		seed = 1;
	}
	public bool GetIsValid()
	{
		return true;
	}
}
