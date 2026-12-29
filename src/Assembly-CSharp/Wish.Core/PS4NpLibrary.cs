// PS4 native layer replaced by a managed no-op stand-in (desktop port).
namespace Wish.Core
{
	public class PS4NpLibrary : object
	{
		public const int SCE_NP_PLUS_FEATURE_REALTIME_MULTIPLAY = 1;
		public const int SCE_NP_PLUS_FEATURE_ASYNC_MULTIPLAY = 2;
		public const int SCE_NP_COUNTRY_CODE_LENGTH = 2;
		public const int SCE_NP_LANGUAGE_CODE_MAX_LEN = 5;
		public PS4NpLibrary() { }
		public static int CheckPlus(int features, ref bool authorized)
		{
			authorized = false; return 0;
		}
		public static int CheckNpAvailability()
		{
			return unchecked((int)0x80550006);
		}
		public static bool GetStateChangedFlag()
		{
			return false;
		}
		public static void ClearStateChangedFlag() { }
		public static int GetLastNotifiedState()
		{
			return (int)SceNpState.SCE_NP_STATE_SIGNED_OUT;
		}
		public static int RegisterStateCallback() { return default; }
		public static int CheckCallback() { return default; }
		public static int InitializeSceNpNotifyPlusFeatureParameter(global::System.IntPtr param, int features)
		{
			return 0;
		}
		public static int NotifyPlusFeature(global::System.IntPtr param) { return default; }
		public static int SetContentRestriction(global::System.IntPtr pRestriction) { return default; }
		public static int GetParentalControlInfo(ref byte pAge, global::System.IntPtr pInfo)
		{
			pAge = 0; return unchecked((int)0x80550006);
		}
		public static int GetAccountCountry(global::System.IntPtr pCountryCode)
		{
			return unchecked((int)0x80550006);
		}
		public static int GetAccountLanguage(global::System.IntPtr pLangCode)
		{
			return unchecked((int)0x80550006);
		}
		public static int GetInitialUserOnlineId(global::System.IntPtr pOnlineId)
		{
			return unchecked((int)0x80550006);
		}
		public static int GetInitialUserAccountId(global::System.IntPtr pAccountId)
		{
			return unchecked((int)0x80550006);
		}
		public static int SetContentRestriction(byte defaultAge, global::System.Collections.Generic.List<global::Wish.Core.PS4NpLibrary.CountryAgeRestriction> countryAgeRestrictions) { return default; }
		public static global::System.IntPtr CreateNotifyPlusParam(int features)
		{
			return global::System.IntPtr.Zero;
		}
		public static int GetParentalControlInfo(ref byte pAge, ref global::Wish.Core.PS4NpLibrary.SceNpParentalControlInfo info)
		{
			pAge = 0; info = default(SceNpParentalControlInfo); return unchecked((int)0x80550006);
		}
		public static string GetAccountCountry()
		{
			return string.Empty;
		}
		public static string GetAccountLanguage()
		{
			return string.Empty;
		}
		public static string GetInitialUserOnlineId()
		{
			return "Player";
		}
		public static ulong GetInitialUserAccountId()
		{
			return 0UL;
		}
		public enum SceNpState : int
		{
			SCE_NP_STATE_UNKNOWN = 0,
			SCE_NP_STATE_SIGNED_OUT = 1,
			SCE_NP_STATE_SIGNED_IN = 2,
		}

		public struct SceNpNotifyPlusFeatureParameter
		{
			public int size;
			public int userId;
			public string padding;
			private ulong features;
			public string reserved;
		}

		public struct SceNpContentRestriction
		{
			public long size;
			public byte defaultAgeRestriction;
			public string padding;
			public int ageRestrictionCount;
			public global::System.IntPtr ageRestriction;
		}

		public struct SceNpCountryCode
		{
			public string data;
			public byte padding;
		}

		public struct SceNpAgeRestriction
		{
			public global::Wish.Core.PS4NpLibrary.SceNpCountryCode countryCode;
			public byte age;
			public string padding;
		}

		public struct SceNpParentalControlInfo
		{
			public bool contentRestriction;
			public bool chatRestriction;
			public bool ugcRestriction;
		}

		public struct SceNpLanguageCode
		{
			public string code;
			public string padding;
		}

		[global::System.Serializable]
		public struct CountryAgeRestriction
		{
			public string countryCode;
			public byte age;
		}
	}
}
