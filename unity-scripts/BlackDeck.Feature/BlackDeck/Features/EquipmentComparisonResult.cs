using System.Collections.Generic;
using BlackDeck.Config;

namespace BlackDeck.Features;

internal class EquipmentComparisonResult : IEquipmentComparisonResult
{
	public IDataModelEquipment FirstEquipment { get; set; }

	public IDataModelEquipment SecondEquipment { get; set; }

	public List<CardDifference> Differences { get; set; }

	IReadOnlyList<ICardDifference> IEquipmentComparisonResult.Differences => null;

	public bool HasDifference(CardPropertyType property)
	{
		return false;
	}

	public ICardDifference GetDifference(CardPropertyType property)
	{
		return null;
	}

	public EquipmentComparisonResult(IDataModelEquipment firstEquipment, IDataModelEquipment secondEquipment, List<CardDifference> differences)
	{
	}
}
