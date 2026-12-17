using System.Collections.Generic;
using System.Globalization;

namespace SayKitInternal;

public static class SayKitLanguageConverter
{
	private static readonly Dictionary<string, SayKitLanguage> _languageMap;

	private static readonly Dictionary<SayKitLanguage, string> _languageReverseMap;

	public static SayKitLanguage ConvertToSayKitLanguage(string code)
	{
		return SayKitLanguage.Afrikaans;
	}

	public static string ConvertFromSayKitLanguage(SayKitLanguage language)
	{
		return null;
	}

	public static string ConvertToIETF(string langCode)
	{
		return null;
	}

	public static string ConvertFromIETF(string code)
	{
		return null;
	}

	public static CultureInfo GetCultureInfoFromCode(string code)
	{
		return null;
	}
}
