using System.Collections.Generic;
using BlackDeck.Config;
using BlackDeck.Data;

namespace BlackDeck.Features;

public class FeatureCardInfo : FeatureBase, IFeatureCardInfo, IFeature
{
	private DataFeatureCardInfo _dataFeatureCardInfo;

	public override void OnInitialized()
	{
	}

	public int GetCardAbilitySlotCount(IDeckCard card)
	{
		return 0;
	}

	public int GetCardEquipmentSlotCount(IDeckCard card)
	{
		return 0;
	}

	public List<string> GetCardAbilityLevelsInfo(IDeckCard card, ConfigEnums.AbilitySlot slot)
	{
		return null;
	}

	public string GetCardAbilityDescription(IDeckCard card, ConfigEnums.AbilitySlot slot, int level)
	{
		return null;
	}

	public string GetCardAbilityDescription(IConfigAbilityBase ability, IDeckCard card)
	{
		return null;
	}

	private string GetCardAbilityShortDescription(IConfigAbilityBase ability)
	{
		return null;
	}

	public Dictionary<EquipmentAttributeType, float> GetCardEquipmentStats(IDataModelEquipment equip, IDeckCard card)
	{
		return null;
	}

	public Dictionary<CardPropertyType, float> GetCardEquipmentStatsRaw(IDataModelEquipment equipment, IDeckCard card)
	{
		return null;
	}

	public Dictionary<CardPropertyType, float> GetCardEquipmentStatsRaw(IDeckCard card)
	{
		return null;
	}

	public Dictionary<CardPropertyType, float> GetCardSkillEffects(IDeckCard card)
	{
		return null;
	}

	public Dictionary<CardPropertyType, float> GetCardSkillEffectsBySlot(IDeckCard card, ConfigEnums.AbilitySlot abilitySlot)
	{
		return null;
	}

	private void ApplyModifier(EquipmentAttributeType attributeType, float value, Dictionary<CardPropertyType, float> stats, IDeckCard card)
	{
	}

	private void ApplyModifier(ConfigEnums.AbilityStatsType attributeType, float value, Dictionary<CardPropertyType, float> stats)
	{
	}

	public bool IsSpecialCardInfo(IConfigCard configCard)
	{
		return false;
	}
}
