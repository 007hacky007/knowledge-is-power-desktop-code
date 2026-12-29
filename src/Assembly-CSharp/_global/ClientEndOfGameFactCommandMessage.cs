// translated from IL2CPP pseudocode
public class ClientEndOfGameFactCommandMessage : global::ClientQuizCommandMessage
{
	public int FactNumber;
	public ClientEndOfGameFactCommandMessage()
	{

	}
	public override bool GetIsValid()
	{
		return action == NetworkLibrary.eAction.EndOfGameFact && FactNumber > 0;
	}
	protected override void DerivedReset()
	{
		FactNumber = 0;
	}
}
