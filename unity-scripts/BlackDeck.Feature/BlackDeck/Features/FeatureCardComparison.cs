using System.Collections.Generic;
using BlackDeck.Config;

namespace BlackDeck.Features;

public class FeatureCardComparison : FeatureBase, IFeatureCardComparison, IFeature
{
	public ICardComparisonResult CompareCards(IDeckCard firstCard, IDeckCard secondCard)
	{
		return null;
	}

	public ICardAbilityComparisonResult CompareCardAbilities(IConfigAbilityBase firstAbility, IConfigAbilityBase secondAbility)
	{
		return null;
	}

	public IEquipmentComparisonResult CompareEquipments(IDataModelEquipment firstEquipment, IDeckCard firstCard, IDataModelEquipment secondEquipment, IDeckCard secondCard)
	{
		return null;
	}

	private void CompareCardProperty<T>(CardPropertyType property, T firstValue, T secondValue, List<CardDifference> differences) where T : notnull
	{
	}
}
