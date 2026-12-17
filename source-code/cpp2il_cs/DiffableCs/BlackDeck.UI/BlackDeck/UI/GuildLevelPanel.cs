namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildLevelPanel : PoolElement
{
	[SerializeField]
	private Slider progressBarSlider; //Field offset: 0x50
	[SerializeField]
	private TMP_Text guildLevelText; //Field offset: 0x58
	[SerializeField]
	[Space]
	private GameObject progressBarState; //Field offset: 0x60
	[SerializeField]
	private RectTransform lootTransform; //Field offset: 0x68
	[SerializeField]
	private Image dotLineImage; //Field offset: 0x70
	[SerializeField]
	private RectTransform pointerRect; //Field offset: 0x78
	[SerializeField]
	private GameObject previousRewardsState; //Field offset: 0x80
	private readonly List<GuildLevelLootItem> _guildLevelItems; //Field offset: 0x88
	private readonly List<GuildLevelFeatureItem> _guildLevelFeatureItems; //Field offset: 0x90

	public RectTransform PointerRect
	{
		 get { } //Length: 8
	}

	public GuildLevelPanel() { }

	public RectTransform get_PointerRect() { }

	public virtual void ResetElement() { }

	public void Setup(IReadOnlyList<IDataModelItem> rewards, int configLevel, int guildLevel, int guildExp, int shopSlotsCount) { }

}

