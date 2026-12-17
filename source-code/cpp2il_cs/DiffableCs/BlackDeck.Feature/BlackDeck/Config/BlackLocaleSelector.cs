namespace BlackDeck.Config;

[DisplayName("Black Locale Selector", null)]
public class BlackLocaleSelector : IStartupLocaleSelector
{

	public BlackLocaleSelector() { }

	[NullableContext(1)]
	public override Locale GetStartupLocale(ILocalesProvider availableLocales) { }

}

