namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class SkillUpgradeSlot : SkillSlot
{
	[SerializeField]
	[Space]
	private TMP_Text oldLevelLabel; //Field offset: 0x108
	[SerializeField]
	private TMP_Text newLevelLabel; //Field offset: 0x110
	[SerializeField]
	private GameObject upgrageState; //Field offset: 0x118
	[SerializeField]
	private GameObject arrowState; //Field offset: 0x120
	[SerializeField]
	private GameObject upgrageTextState; //Field offset: 0x128
	private IAbilitiesObjects _skillData; //Field offset: 0x130

	public SkillUpgradeSlot() { }

	public void Setup(IDeckCard deckCard, IReadOnlyList<IAbilitiesObjects> skills, AbilitySlot slotType, int oldLevel, int newLevel) { }

}

