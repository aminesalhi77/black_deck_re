namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class Language
{
	public const string All = "All"; //Field offset: 0x0
	public const string English = "English"; //Field offset: 0x0
	public const string Russian = "Russian"; //Field offset: 0x0
	public const string German = "German"; //Field offset: 0x0
	public const string French = "French"; //Field offset: 0x0
	public const string Spanish = "Spanish"; //Field offset: 0x0
	public const string Italian = "Italian"; //Field offset: 0x0
	public const string Portuguese = "Portuguese"; //Field offset: 0x0
	public const string Japanese = "Japanese"; //Field offset: 0x0
	public const string Chinese = "Chinese"; //Field offset: 0x0
	public const string Korean = "Korean"; //Field offset: 0x0
	public const string Ukrainian = "Ukrainian"; //Field offset: 0x0
	public static String[] AllLanguages; //Field offset: 0x0

	private static Language() { }

	public Language() { }

	public static Locale BlackDeckLocaleToUnityLocale(string lang, ILocalesProvider availableLocales) { }

	public static string FromSayKitLangToBlackDeck(SayKitLanguage lang) { }

	public static string LanguageCodeForNakama(string gameLanguage) { }

	public static string LanguageCodeForPlayFab(string gameLanguage) { }

	public static string LanguageCodeNakamaToBlackDeck(string languageCode) { }

	public static string LocTableToOurLanguageFormat(string locTableLang) { }

	public static string UnityLocaleToBlackDeckLocale(Locale loc) { }

}

