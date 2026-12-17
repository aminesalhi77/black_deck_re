namespace UnityEngine.Localization.Settings;

[Nullable(0)]
[NullableContext(1)]
public class SystemLocaleSelector : IStartupLocaleSelector
{

	public SystemLocaleSelector() { }

	private static Locale FindLocaleOrFallback(LocaleIdentifier localeIdentifier, ILocalesProvider availableLocales) { }

	private static string GetAndroidDeviceLanguage() { }

	protected override SystemLanguage GetApplicationSystemLanguage() { }

	public override Locale GetStartupLocale(ILocalesProvider availableLocales) { }

	protected override CultureInfo GetSystemCulture() { }

}

