namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TownHallCardClassItem : BaseElement
{
	private const string LevelTextFormat = "{0}/{1}"; //Field offset: 0x0
	private const string SilverBonusTextFormat = "<voffset=-0.05em><sprite color=#d9dfe9 name=Heart></voffset> +{0}%"; //Field offset: 0x0
	private const string GoldBonusTextFormat = "<voffset=-0.05em><sprite color=#fdff89 name=Heart></voffset><color=#fdff89> +{0}%"; //Field offset: 0x0
	private const int GoldBackLevel = 5; //Field offset: 0x0
	[CompilerGenerated]
	private Action<CardClassType> OnItemSelected; //Field offset: 0x30
	[SerializeField]
	private CardClassType cardClass; //Field offset: 0x38
	[SerializeField]
	[Space]
	private Image selectStateImage; //Field offset: 0x40
	[SerializeField]
	private Image backImage; //Field offset: 0x48
	[SerializeField]
	[Space]
	private Sprite blackBackSprite; //Field offset: 0x50
	[SerializeField]
	private Sprite silverBackSprite; //Field offset: 0x58
	[SerializeField]
	private Sprite goldBackSprite; //Field offset: 0x60
	[SerializeField]
	[Space]
	private TMP_Text levelText; //Field offset: 0x68
	[SerializeField]
	private TMP_Text maxLevelText; //Field offset: 0x70
	[SerializeField]
	private TMP_Text bonusText; //Field offset: 0x78
	[SerializeField]
	[Space]
	private RectTransform particleRectTransform; //Field offset: 0x80

	public event Action<CardClassType> OnItemSelected
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public CardClassType CardClass
	{
		 get { } //Length: 8
	}

	public RectTransform ParticleRectTransform
	{
		 get { } //Length: 8
	}

	public TownHallCardClassItem() { }

	[CompilerGenerated]
	public void add_OnItemSelected(Action<CardClassType> value) { }

	public void EnableSelectStateImage(bool isEnable) { }

	public CardClassType get_CardClass() { }

	public RectTransform get_ParticleRectTransform() { }

	[CompilerGenerated]
	public void remove_OnItemSelected(Action<CardClassType> value) { }

	public virtual void ResetElement() { }

	public void SelectCardClassItemTap() { }

	[NullableContext(2)]
	public void Setup(IDataModelCardClass classData) { }

}

