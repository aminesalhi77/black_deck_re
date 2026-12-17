using System.Collections.Generic;
using BlackDeck.Config;

namespace BlackDeck;

public interface IEquipmentComparisonResult
{
	IDataModelEquipment FirstEquipment { get; }

	IDataModelEquipment SecondEquipment { get; }

	IReadOnlyList<ICardDifference> Differences { get; }

	bool HasDifference(CardPropertyType property);

	ICardDifference GetDifference(CardPropertyType property);
}
