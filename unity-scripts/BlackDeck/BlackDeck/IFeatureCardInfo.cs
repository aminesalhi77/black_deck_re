using System.Collections.Generic;
using BlackDeck.Config;

namespace BlackDeck;

public interface IFeatureCardInfo : IFeature
{
	string GetCardAbilityDescription(IConfigAbilityBase ability, IDeckCard card);

	List<string> GetCardAbilityLevelsInfo(IDeckCard card, ConfigEnums.AbilitySlot slot);

	string GetCardAbilityDescription(IDeckCard card, ConfigEnums.AbilitySlot slot, int level);

	Dictionary<CardPropertyType, float> GetCardSkillEffectsBySlot(IDeckCard card, ConfigEnums.AbilitySlot abilitySlot);

	bool IsSpecialCardInfo(IConfigCard configCard);
}
