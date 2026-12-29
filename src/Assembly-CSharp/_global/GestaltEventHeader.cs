// translated from IL2CPP pseudocode
[global::System.Serializable]
public class GestaltEventHeader : object
{
	public string user_id;
	public string client_ipaddress;
	public string title_id;
	public string session_id;
	public long client_timestamp;
	public int client_timezone;
	public GestaltEventHeader()
	{
		user_id = string.Empty;
		client_ipaddress = string.Empty;
		title_id = string.Empty;
		session_id = string.Empty;
	}
}
