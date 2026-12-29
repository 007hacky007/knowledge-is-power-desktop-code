// translated from IL2CPP pseudocode
public class SkuConfiguration : object
{
	public static readonly string titleID;
	public static readonly string communicationID;
	public static readonly string buildVersion;
	public static readonly string discID;
	public static readonly bool includeTrophies;
	public SkuConfiguration()
	{

	}

	static SkuConfiguration()
	{
		titleID = "CUSA09558";
		communicationID = "CUSA09558_00";
		buildVersion = "01.01";
		discID = "1";
		includeTrophies = true;
	}
}
