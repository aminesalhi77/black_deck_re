using System.Collections.Generic;

namespace BlackDeck;

public interface ILocalizationSheet
{
	IReadOnlyList<ILocalizationData> LocalizationData { get; }
}
