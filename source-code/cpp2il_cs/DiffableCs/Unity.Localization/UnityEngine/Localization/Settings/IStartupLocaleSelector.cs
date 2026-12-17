namespace UnityEngine.Localization.Settings;

[NullableContext(1)]
public interface IStartupLocaleSelector
{

	public Locale GetStartupLocale(ILocalesProvider availableLocales) { }

}

