namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class SkillPanel : PoolElement
{
	[SerializeField]
	private DownloadImage iconImage; //Field offset: 0x50
	[SerializeField]
	private TMP_Text labelText; //Field offset: 0x58
	[SerializeField]
	private TMP_Text infoText; //Field offset: 0x60
	private IFeatureCardInfo _featureCardInfo; //Field offset: 0x68

	public SkillPanel() { }

	public virtual void OnCreate() { }

	public virtual void ResetElement() { }

	public void Setup(IDeckCard deckCard, IConfigAbilityBase skillData, AbilitySlot slotType, int level) { }

}

