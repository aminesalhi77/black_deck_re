namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TraitifyInfoLevelItem : PoolElement
{
	[SerializeField]
	private TraitIcon levelOpenPanel; //Field offset: 0x50
	[SerializeField]
	private TraitIcon levelClosePanel; //Field offset: 0x58
	[SerializeField]
	[Space]
	private TraitSkillIcon skillOpenPanel; //Field offset: 0x60
	[SerializeField]
	private TraitSkillIcon skillClosePanel; //Field offset: 0x68
	[SerializeField]
	[Space]
	private TMP_Text strenghtStatText; //Field offset: 0x70
	[SerializeField]
	private TMP_Text antiCritChanceStatText; //Field offset: 0x78
	[SerializeField]
	private TMP_Text antiCritDamageStatText; //Field offset: 0x80
	[SerializeField]
	[Space]
	private GameObject highlightPanel; //Field offset: 0x88
	[SerializeField]
	[Space]
	private Image lockStateImage; //Field offset: 0x90
	[SerializeField]
	[Space]
	private Image topLineImage; //Field offset: 0x98

	public TraitifyInfoLevelItem() { }

	public virtual void ResetElement() { }

	public void Setup(TraitifyInfoPopUpDynamicController controller) { }

}

