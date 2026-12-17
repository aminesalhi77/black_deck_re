using System.Collections.Generic;

namespace BlackDeck;

public interface IFeatureFastSacrifice : IFeature
{
	IReadOnlyDictionary<string, int> FastSelectedDictionary { get; }

	void ResetFastSelect();

	void RemoveSelected(string key);

	IReadOnlyList<ICardBase> SelectCards(IDeckCard cardToUpgrade, IEnumerable<ICardBase> selected, IEnumerable<ICardBase> cards, IEnumerable<ICardBase> resources, bool isRealSelection = true);
}
