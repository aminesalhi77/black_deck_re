namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureCardComparison : IFeature
{

	public ICardAbilityComparisonResult CompareCardAbilities(IConfigAbilityBase firstAbility, IConfigAbilityBase secondAbility) { }

	public ICardComparisonResult CompareCards(IDeckCard firstCard, IDeckCard secondCard) { }

	public IEquipmentComparisonResult CompareEquipments(IDataModelEquipment firstEquipment, IDeckCard firstCard, IDataModelEquipment secondEquipment, IDeckCard secondCard) { }

}

