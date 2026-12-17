using System.Collections.Generic;

namespace BlackDeck;

public interface ILocalizationData
{
	string ID { get; }

	IReadOnlyList<ILocalizationLanguageData> LanguagesData { get; }
}
