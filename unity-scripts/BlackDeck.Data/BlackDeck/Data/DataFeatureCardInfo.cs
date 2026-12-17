using System.Collections.Generic;
using BlackDeck.Config;

namespace BlackDeck.Data;

public class DataFeatureCardInfo : DataFeatureBase
{
	public Dictionary<CardPropertyType, float> GetCardSkillEffects(IDeckCard card)
	{
		return null;
	}

	public Dictionary<EquipmentAttributeType, float> GetCardEquipmentStats(IDeckCard card)
	{
		return null;
	}

	public Dictionary<CardPropertyType, float> GetCardEquipmentStatsRaw(IDeckCard card)
	{
		return null;
	}

	public void ApplyModifier(EquipmentAttributeType attributeType, float value, Dictionary<CardPropertyType, float> stats, IDeckCard card)
	{
	}

	public void ApplyModifier(ConfigEnums.AbilityStatsType attributeType, float value, Dictionary<CardPropertyType, float> stats)
	{
	}
}
