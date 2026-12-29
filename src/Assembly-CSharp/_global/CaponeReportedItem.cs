// translated from IL2CPP pseudocode
[global::System.Serializable]
public class CaponeReportedItem : object
{
	public global::CaponeReport.Language contentLanguageId;
	public long creationDate;
	public string mimeType;
	public string owner;
	public string ownerAccountId;
	public string ownerCountryCode;
	public string sourceItemId;
	public global::CaponeReportedItemExtraInfo extraInfo;
	public string fileData;
	public string fileSuffix;
	public CaponeReportedItem()
	{
		fileData = string.Empty;
		fileSuffix = string.Empty;
	}
}
