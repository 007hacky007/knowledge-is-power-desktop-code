// translated from IL2CPP pseudocode
[global::System.Serializable]
public class GestaltEventKIPGameEnd : global::GestaltEventData
{
	public string event_type;
	public int num_players;
	public int number_games_this_session;
	public global::GestaltEventKIPGameEnd.EndReason end_reason;
	public int duration_secs;
	public GestaltEventKIPGameEnd()
	{
		event_type = "GameEnd";
	}
	public override void Reset()
	{
		num_players = 0;
		number_games_this_session = 0;
		end_reason = GestaltEventKIPGameEnd.EndReason.NotSet;
		duration_secs = 0;
	}

	public enum EndReason : int
	{
		NotSet = 0,
		Finished = 1,
		OfflineQuitFromMenu = 2,
		OnlineHostOrderedRestart = 3,
		OnlineChoseKick = 4,
		OnlineWasKicked = 5,
		OnlineTooFewPlayers = 6,
		OnlineLostConnection = 7,
		OnlineLeftSession = 8,
		OnlineChoseRestart = 9,
		OnlineManuallySignedOut = 10,
		AcceptedInvitation = 11,
		StartedPlayTogether = 12,
	}
}
