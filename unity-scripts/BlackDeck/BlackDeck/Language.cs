using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

namespace BlackDeck;

public class Language
{
	public const string All = "All";

	public const string English = "English";

	public const string Russian = "Russian";

	public const string German = "German";

	public const string French = "French";

	public const string Spanish = "Spanish";

	public const string Italian = "Italian";

	public const string Portuguese = "Portuguese";

	public const string Japanese = "Japanese";

	public const string Chinese = "Chinese";

	public const string Korean = "Korean";

	public const string Ukrainian = "Ukrainian";

	public static string[] AllLanguages;

	public static string FromSayKitLangToBlackDeck(SayKitLanguage lang)
	{
		return null;
	}

	public static string LanguageCodeForPlayFab(string gameLanguage)
	{
		return null;
	}

	public static string LanguageCodeForNakama(string gameLanguage)
	{
		return null;
	}

	public static string LanguageCodeNakamaToBlackDeck(string languageCode)
	{
		return null;
	}

	public static string LocTableToOurLanguageFormat(string locTableLang)
	{
		return null;
	}

	public static string UnityLocaleToBlackDeckLocale(Locale loc)
	{
		return null;
	}

	public static Locale BlackDeckLocaleToUnityLocale(string lang, ILocalesProvider availableLocales)
	{
		return null;
	}
}
