namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureCardInfo : IFeature
{

	public string GetCardAbilityDescription(IConfigAbilityBase ability, IDeckCard card) { }

	public string GetCardAbilityDescription(IDeckCard card, AbilitySlot slot, int level) { }

	public List<String> GetCardAbilityLevelsInfo(IDeckCard card, AbilitySlot slot) { }

	public Dictionary<CardPropertyType, Single> GetCardSkillEffectsBySlot(IDeckCard card, AbilitySlot abilitySlot) { }

	public bool IsSpecialCardInfo(IConfigCard configCard) { }

}

