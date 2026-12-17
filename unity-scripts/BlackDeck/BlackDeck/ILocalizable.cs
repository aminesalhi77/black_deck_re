namespace BlackDeck;

public interface ILocalizable
{
	LocalizationValidationResult ValidateLocalizations(ILocalization localization);
}
