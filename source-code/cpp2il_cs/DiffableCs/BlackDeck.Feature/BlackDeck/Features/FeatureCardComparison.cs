namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class FeatureCardComparison : FeatureBase, IFeatureCardComparison, IFeature
{

	public FeatureCardComparison() { }

	public override ICardAbilityComparisonResult CompareCardAbilities(IConfigAbilityBase firstAbility, IConfigAbilityBase secondAbility) { }

	private void CompareCardProperty(CardPropertyType property, T firstValue, T secondValue, List<CardDifference> differences) { }

	public override ICardComparisonResult CompareCards(IDeckCard firstCard, IDeckCard secondCard) { }

	public override IEquipmentComparisonResult CompareEquipments(IDataModelEquipment firstEquipment, IDeckCard firstCard, IDataModelEquipment secondEquipment, IDeckCard secondCard) { }

}

