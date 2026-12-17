namespace BlackDeck;

public interface IFeatureCardComparison : IFeature
{
	ICardComparisonResult CompareCards(IDeckCard firstCard, IDeckCard secondCard);

	ICardAbilityComparisonResult CompareCardAbilities(IConfigAbilityBase firstAbility, IConfigAbilityBase secondAbility);

	IEquipmentComparisonResult CompareEquipments(IDataModelEquipment firstEquipment, IDeckCard firstCard, IDataModelEquipment secondEquipment, IDeckCard secondCard);
}
