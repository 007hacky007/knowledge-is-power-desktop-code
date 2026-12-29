// translated from IL2CPP pseudocode
public class OnlineShortIntroMessage : global::JSONMessage, global::IValidatable
{
	public bool ShortIntro;
	public OnlineShortIntroMessage()
	{

	}
	protected override void MessageReset()
	{
		ShortIntro = false;
	}
	public bool GetIsValid()
	{
		return true;
	}
}
