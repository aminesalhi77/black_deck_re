using System;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

namespace BlackDeck.Config;

[Serializable]
[DisplayName("Black Locale Selector", null)]
public class BlackLocaleSelector : IStartupLocaleSelector
{
	public Locale GetStartupLocale(ILocalesProvider availableLocales)
	{
		return null;
	}
}
