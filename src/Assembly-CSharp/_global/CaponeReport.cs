// translated from IL2CPP pseudocode
[global::System.Serializable]
public abstract class CaponeReport : object
{
	public string version;
	public string sourceId;
	public global::CaponeReport.Platform platformId;
	public global::CaponeReport.ReportReason reportReasonId;
	public string reporter;
	public string reporterAccountId;
	public string reporterCountryCode;
	public string reporterDescription;
	public global::CaponeReport.Language reportLanguageId;
	public long reportTime;
	protected CaponeReport()
	{
		version = "2.0";
		sourceId = string.Empty;
		platformId = CaponeReport.Platform.PS4;
		reporter = string.Empty;
		reporterAccountId = string.Empty;
		reporterCountryCode = string.Empty;
		reporterDescription = string.Empty;
		reportLanguageId = CaponeReport.Language.en;
	}

	public enum Platform : int
	{
		PS3 = 1,
		PSP = 2,
		Web = 3,
		PC = 5,
		PSVita = 6,
		PS4 = 7,
		Mobile = 8,
		PSVR = 9,
	}

	public enum Language : int
	{
		ja = 0,
		en = 1,
		fr = 2,
		es = 3,
		de = 4,
		it = 5,
		nl = 6,
		pt = 7,
		ru = 8,
		ko = 9,
		zhTW = 10,
		zhCN = 11,
		fi = 23,
		sv = 13,
		da = 14,
		no = 15,
		pl = 16,
		ptBR = 17,
		enGB = 18,
		tr = 19,
		esMX = 20,
		ar = 21,
		frca = 22,
		gr = 4001,
		cz = 4004,
		hu = 4005,
	}

	public enum ReportReason : int
	{
		MatureViolence = 0,
		MatureSexualContent = 1,
		MatureDrugs = 2,
		OffensiveSwearingorBadLanguage = 3,
		OffensiveDiscrimination = 4,
		BullyingHarassment = 5,
		Advertising = 6,
		Defamation = 7,
		Copyright = 8,
		ImpersonatingSCEOfficial = 9,
		ImpersonatingAnotherUser = 10,
		InappropriateOnlineID = 11,
		SolicitationforPersonalInfo = 12,
		ExcessiveSwearingVulgarLanguage = 14,
		CheatingGlitching = 15,
		DisruptingGameplay = 16,
		RudeVulgarLanguage = 17,
		AskingforPersonalInformation = 18,
		DescribesDepictsIllegalAct = 19,
		ImpersonatingaRepresentative = 20,
		Spam = 32,
		Other = 99,
		Pornographic = 21,
		ChildAbuse = 22,
		HarassmentofPlayer = 23,
		RaceEthnicorReligiousHarassment = 24,
		GenderorSexualOrientationHarassment = 25,
		DiseaseorDisabilityHarassment = 26,
		ThreatofViolence = 27,
		GraphicViolence = 28,
		SelfHarmorSuicide = 29,
		VandalismorTheft = 30,
		DrugUse = 31,
	}

	public enum Region : int
	{
		SCEA = 1,
		SCEE = 2,
		SCEJ = 3,
		SCEAsia = 4,
	}
}
