namespace BlackDeck;

[NullableContext(1)]
public interface ILocalizable
{

	public LocalizationValidationResult ValidateLocalizations(ILocalization localization) { }

}

