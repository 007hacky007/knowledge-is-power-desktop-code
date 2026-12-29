// translated from IL2CPP pseudocode
public class NetworkLibrary : object
{
	public static readonly string Version;
	public NetworkLibrary()
	{

	}
	static NetworkLibrary()
	{
		Version = "KIP_2016-11-14-1222";
	}

	public enum eAction : int
	{
		NotSet = -1,
		Idle = 1,
		ContinueButton = 4,
		HoldingScreen = 5,
		StartGameButtonPrompt = 14,
		EndOfGameMessage = 15,
		Pause = 29,
		Unpause = 30,
		EditProfile = 31,
		EndOfGameFact = 32,
	}

	public enum eHoldingScreenType : int
	{
		NONE = 0,
		BLANK = 1,
		LOOK_AT_TV = 4,
		WAITING_FOR_NEW_JOINERS = 5,
		CUSTOM_MESSAGE = 6,
		REJOIN = 8,
		GET_READY = 9,
	}

	public enum eDisconnectDisplayMessage : int
	{
		Default = 0,
		GameFull = 2,
		ConnectionFailed = 3,
		ConnectionRejected = 4,
		VersionDisparity = 5,
		OnlyOnePlayer = 6,
		ConnectionNotAllowed = 7,
		HotSpotEstablished = 8,
	}
}
