using BlackDeck.Config;

namespace BlackDeck;

public interface IPropertyLocalizationKey
{
	CardPropertyType Property { get; }

	string Key { get; }

	string LeftValue { get; }

	string RightValue { get; }
}
