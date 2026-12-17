using System;
using System.Collections.Generic;

namespace SayKitInternal;

public class SKLocalizationService
{
	public static SayKitLanguage currentLanguage;

	private static string _eventExtra;

	private const string TAG = "[SKLocalizationService]";

	private const string SAYKIT_UNITY_OVERRIDE_SYSTEM_LANGUAGES = "SAYKIT_UNITY_OVERRIDE_SYSTEM_LANGUAGES";

	private const string SAYKIT_ASSETS_PATH = "SayKit/Localizations";

	public static SKLocalizationService Instance { get; }

	public List<KeyValuePair<string, Dictionary<string, string>>> LocalizedMessages { get; set; }

	public void SaveOverrideLanguage(string language)
	{
	}

	public SayKitLanguage GetOverrideLanguage()
	{
		return SayKitLanguage.Afrikaans;
	}

	public bool HasLocalizedMessage(string code)
	{
		return false;
	}

	public (string, bool) GetLocalizedMessage(string code, string val1 = null, string val2 = null, string val3 = null, string val4 = null, string val5 = null)
	{
		return default;
	}

	private string ReplacePlaceholders(string text, string val1, string val2, string val3, string val4, string val5)
	{
		return null;
	}

	public void ChangeLanguage(string language, Action<bool> OnLanguageChanged)
	{
	}

	public void InitializeLocalGameMessages()
	{
	}

	public void SetupRemoteMessages(string data)
	{
	}

	private void SetupLocalMessages(string language = "", Action<bool> OnLanguageChanged = null)
	{
	}

	private void AddLang(string language)
	{
	}

	public string GenerateLanguageKey(string language, string hash)
	{
		return null;
	}

	public string GetLanguageFromKey(string key)
	{
		return null;
	}

	public string GetHashFromKey(string key)
	{
		return null;
	}

	public void DownloadLocalizationsWithAttempts(string url, string body, int attempts, Action<string, string> responseCallback)
	{
	}

	private bool GetPriorityLanguages(out string[] priorityLanguages)
	{
		priorityLanguages = null;
		return false;
	}

	private bool GetLanguageFromPath(string path, out string lang)
	{
		lang = null;
		return false;
	}

	private bool GetRemoteLocalizationDict(string data, out Dictionary<string, string> remoteDict)
	{
		remoteDict = null;
		return false;
	}

	private KeyValuePair<string, Dictionary<string, string>>? ResolveLocalization(string language, Dictionary<string, string> remoteDictionary, Dictionary<string, KeyValuePair<string, Dictionary<string, string>>> localDictionary)
	{
		return null;
	}
}
