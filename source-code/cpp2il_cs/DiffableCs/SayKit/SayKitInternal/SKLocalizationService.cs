namespace SayKitInternal;

[Nullable(0)]
[NullableContext(1)]
public class SKLocalizationService
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<KeyValuePair`2<String, Dictionary`2<String, String>>, KeyValuePair`2<String, Dictionary`2<String, String>>> <>9__19_1; //Field offset: 0x8
		[Nullable(0)]
		public static Func<KeyValuePair`2<String, Dictionary`2<String, String>>, String> <>9__19_2; //Field offset: 0x10
		[Nullable(0)]
		public static Func<KeyValuePair`2<String, Dictionary`2<String, String>>, String> <>9__20_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal string <SetupLocalMessages>b__20_0(KeyValuePair<String, Dictionary`2<String, String>> p) { }

		[NullableContext(0)]
		internal KeyValuePair<String, Dictionary`2<String, String>> <SetupRemoteMessages>b__19_1(KeyValuePair<String, Dictionary`2<String, String>> pair) { }

		[NullableContext(0)]
		internal string <SetupRemoteMessages>b__19_2(KeyValuePair<String, Dictionary`2<String, String>> p) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass14_0
	{
		[Nullable(0)]
		public string code; //Field offset: 0x10

		public <>c__DisplayClass14_0() { }

		[NullableContext(0)]
		internal bool <HasLocalizedMessage>b__0(KeyValuePair<String, Dictionary`2<String, String>> pair) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass15_0
	{
		[Nullable(0)]
		public string code; //Field offset: 0x10

		public <>c__DisplayClass15_0() { }

		[NullableContext(0)]
		internal bool <GetLocalizedMessage>b__0(KeyValuePair<String, Dictionary`2<String, String>> kv) { }

	}

	[CompilerGenerated]
	private static readonly SKLocalizationService <Instance>k__BackingField; //Field offset: 0x0
	private const string TAG = "[SKLocalizationService]"; //Field offset: 0x0
	private const string SAYKIT_UNITY_OVERRIDE_SYSTEM_LANGUAGES = "SAYKIT_UNITY_OVERRIDE_SYSTEM_LANGUAGES"; //Field offset: 0x0
	private const string SAYKIT_ASSETS_PATH = "SayKit/Localizations"; //Field offset: 0x0
	public static SayKitLanguage currentLanguage; //Field offset: 0x8
	private static string _eventExtra; //Field offset: 0x10
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1, 1, 1, 1})]
	private List<KeyValuePair`2<String, Dictionary`2<String, String>>> <LocalizedMessages>k__BackingField; //Field offset: 0x10

	public static SKLocalizationService Instance
	{
		[CompilerGenerated]
		 get { } //Length: 88
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1, 1, 1, 1})]
	public List<KeyValuePair`2<String, Dictionary`2<String, String>>> LocalizedMessages
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	private static SKLocalizationService() { }

	public SKLocalizationService() { }

	[CompilerGenerated]
	[NullableContext(0)]
	private string <SetupRemoteMessages>b__19_0(KeyValuePair<String, Dictionary`2<String, String>> pair) { }

	private void AddLang(string language) { }

	public void ChangeLanguage(string language, Action<Boolean> OnLanguageChanged) { }

	public void DownloadLocalizationsWithAttempts(string url, string body, int attempts, Action<String, String> responseCallback) { }

	public string GenerateLanguageKey(string language, string hash) { }

	[CompilerGenerated]
	public static SKLocalizationService get_Instance() { }

	[CompilerGenerated]
	public List<KeyValuePair`2<String, Dictionary`2<String, String>>> get_LocalizedMessages() { }

	public string GetHashFromKey(string key) { }

	public string GetLanguageFromKey(string key) { }

	private bool GetLanguageFromPath(string path, out string lang) { }

	public ValueTuple<String, Boolean> GetLocalizedMessage(string code, string val1 = null, string val2 = null, string val3 = null, string val4 = null, string val5 = null) { }

	public SayKitLanguage GetOverrideLanguage() { }

	private bool GetPriorityLanguages(out String[] priorityLanguages) { }

	private bool GetRemoteLocalizationDict(string data, out Dictionary<String, String>& remoteDict) { }

	public bool HasLocalizedMessage(string code) { }

	public void InitializeLocalGameMessages() { }

	private string ReplacePlaceholders(string text, string val1, string val2, string val3, string val4, string val5) { }

	private Nullable<KeyValuePair`2<String, Dictionary`2<String, String>>> ResolveLocalization(string language, Dictionary<String, String> remoteDictionary, Dictionary<String, KeyValuePair`2<String, Dictionary`2<String, String>>> localDictionary) { }

	public void SaveOverrideLanguage(string language) { }

	[CompilerGenerated]
	public void set_LocalizedMessages(List<KeyValuePair`2<String, Dictionary`2<String, String>>> value) { }

	private void SetupLocalMessages(string language = "", Action<Boolean> OnLanguageChanged = null) { }

	public void SetupRemoteMessages(string data) { }

}

