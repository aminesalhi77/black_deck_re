namespace BlackDeck.UI;

public class SkillMiniSlot : SkillSlot
{

	public SkillMiniSlot() { }

	[NullableContext(1)]
	public virtual void Setup(IDeckCard deckCard, IAbilitiesObjects skillData, AbilitySlot slotType, int level, bool isOneLevel, bool isForceUnlock, bool isForceFirstLevelUpdate = false) { }

}

