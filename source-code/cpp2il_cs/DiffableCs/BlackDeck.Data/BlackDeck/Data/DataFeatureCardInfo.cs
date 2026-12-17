namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
public class DataFeatureCardInfo : DataFeatureBase
{

	public DataFeatureCardInfo() { }

	public void ApplyModifier(EquipmentAttributeType attributeType, float value, Dictionary<CardPropertyType, Single> stats, IDeckCard card) { }

	public void ApplyModifier(AbilityStatsType attributeType, float value, Dictionary<CardPropertyType, Single> stats) { }

	public Dictionary<EquipmentAttributeType, Single> GetCardEquipmentStats(IDeckCard card) { }

	public Dictionary<CardPropertyType, Single> GetCardEquipmentStatsRaw(IDeckCard card) { }

	public Dictionary<CardPropertyType, Single> GetCardSkillEffects(IDeckCard card) { }

}

