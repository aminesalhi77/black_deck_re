namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class SummonDropRateTitle : PoolElement
{
	[CompilerGenerated]
	private static Action<SummonDropRateTitle> OnOpenChanged; //Field offset: 0x0
	private const string FeaturedLocalizationKey = "Windows.SummonDropRates.Featured"; //Field offset: 0x0
	[Header("Texts")]
	[SerializeField]
	private TMP_Text starsText; //Field offset: 0x50
	[SerializeField]
	private TMP_Text rarityText; //Field offset: 0x58
	[SerializeField]
	private TMP_Text featuredText; //Field offset: 0x60
	[SerializeField]
	private TMP_Text chanceText; //Field offset: 0x68
	[SerializeField]
	private GameObject textGlow; //Field offset: 0x70
	[SerializeField]
	private GameObject panelGlow; //Field offset: 0x78
	[SerializeField]
	private GameObject x2Icon; //Field offset: 0x80
	[Header("Foldout")]
	[SerializeField]
	private DefaultButton contentSwitchButton; //Field offset: 0x88
	[SerializeField]
	private Image contentSwitchImage; //Field offset: 0x90
	[SerializeField]
	private Sprite contentClosedIcon; //Field offset: 0x98
	[SerializeField]
	private Sprite contentOpenedIcon; //Field offset: 0xA0
	private ILocalization _localization; //Field offset: 0xA8
	private IConfigSummon _summonConfig; //Field offset: 0xB0
	private IFeatureSummon _featureSummon; //Field offset: 0xB8
	private bool _isContentOpen; //Field offset: 0xC0
	private string _summonRarityType; //Field offset: 0xC8
	private SummonDropRateContent _content; //Field offset: 0xD0

	public static event Action<SummonDropRateTitle> OnOpenChanged
	{
		[CompilerGenerated]
		 add { } //Length: 204
		[CompilerGenerated]
		 remove { } //Length: 204
	}

	public bool IsOpen
	{
		 get { } //Length: 8
	}

	public string RarityType
	{
		 get { } //Length: 8
	}

	public SummonDropRateTitle() { }

	[CompilerGenerated]
	public static void add_OnOpenChanged(Action<SummonDropRateTitle> value) { }

	public bool get_IsOpen() { }

	public string get_RarityType() { }

	private string GetCardType(SummonRarityType rarity) { }

	public virtual void OnCreate() { }

	public void OnFoldoutButtonClick() { }

	private void OnValidate() { }

	[CompilerGenerated]
	public static void remove_OnOpenChanged(Action<SummonDropRateTitle> value) { }

	private void SetChanceText(float chance, bool isIncreasedChances, SummonRarityType summonRarityType) { }

	private void SetFoldState(bool isOpen) { }

	private void SetRarityText(RarityType rarityType, SummonRarityType summonRarityType) { }

	private void SetStarsText(RarityType rarityType, SummonRarityType summonRarityType) { }

	public void Setup(RarityType rarityType, SummonRarityType summonRarityType, float chance, bool isIncreasedChances, bool isUnfolded, SummonDropRateContent content) { }

}

