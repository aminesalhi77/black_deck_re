namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class SkillUpgradePanel : PoolElement
{
	private readonly List<PoolElement> _dynamicElements; //Field offset: 0x50
	[SerializeField]
	private SkillUpgradeSlot skillUpgradeSlot; //Field offset: 0x58
	[SerializeField]
	private RectTransform skillContainer; //Field offset: 0x60

	public SkillUpgradePanel() { }

	public virtual void ResetElement() { }

	public void Setup(IDeckCard deckCard, AbilitySlot slot, int oldLevel, int newLevel) { }

}

