namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TownHallFactionsPanel : BaseElement
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass29_0
	{
		public Leagues leagueType; //Field offset: 0x10

		public <>c__DisplayClass29_0() { }

		[NullableContext(0)]
		internal bool <Setup>b__0(IConfigArenaLeague l) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass33_0
	{
		public FractionType fractionType; //Field offset: 0x10
		[Nullable(0)]
		public Func<FractionElement, Boolean> <>9__0; //Field offset: 0x18

		public <>c__DisplayClass33_0() { }

		[NullableContext(0)]
		internal bool <Upgraded>b__0(FractionElement element) { }

	}

	private const string Level = "Windows.TownHall.Level"; //Field offset: 0x0
	private const string BonusFormat = "<color=#5aff00>+{0}%</color>"; //Field offset: 0x0
	[SerializeField]
	[Space]
	private List<FractionType> fractionTypes; //Field offset: 0x30
	[SerializeField]
	private List<FractionSettings> fractionSettingsList; //Field offset: 0x38
	[SerializeField]
	private List<FractionElement> elements; //Field offset: 0x40
	[SerializeField]
	[Space]
	private TMP_Text leagueNameText; //Field offset: 0x48
	[SerializeField]
	private TMP_Text leagueBonusText; //Field offset: 0x50
	[SerializeField]
	private TMP_Text cupsCount; //Field offset: 0x58
	[SerializeField]
	[Space]
	private GameObject nonSelectPanel; //Field offset: 0x60
	[SerializeField]
	private GameObject selectPanel; //Field offset: 0x68
	[SerializeField]
	private GameObject upgradeButton; //Field offset: 0x70
	[SerializeField]
	private GameObject upgradeAltButton; //Field offset: 0x78
	[SerializeField]
	private GameObject maxLevelButton; //Field offset: 0x80
	[SerializeField]
	private GameObject prevLevelPanel; //Field offset: 0x88
	[SerializeField]
	private GameObject arrowPanel; //Field offset: 0x90
	[SerializeField]
	[Space]
	private TMP_Text selectedFractionName; //Field offset: 0x98
	[SerializeField]
	private TMP_Text prevLevel; //Field offset: 0xA0
	[SerializeField]
	private TMP_Text prevBonus; //Field offset: 0xA8
	[SerializeField]
	private TMP_Text level; //Field offset: 0xB0
	[SerializeField]
	private TMP_Text levelBonus; //Field offset: 0xB8
	[SerializeField]
	private TMP_Text price; //Field offset: 0xC0
	[SerializeField]
	private TMP_Text priceAlt; //Field offset: 0xC8
	[SerializeField]
	private ParticlePlay upFx; //Field offset: 0xD0
	private IFeatureTownHall _featureTownHall; //Field offset: 0xD8
	private IFeatureArena _featureArena; //Field offset: 0xE0
	private IFeatureAlerts _featureAlerts; //Field offset: 0xE8
	private FractionElement _selectedElement; //Field offset: 0xF0
	private UniTask _upgrade; //Field offset: 0xF8

	public TownHallFactionsPanel() { }

	public virtual void OnCreate() { }

	private void OnDestroy() { }

	private void OnTownHallUpgraded(FractionType fractionType) { }

	public virtual void ResetElement() { }

	private void SelectElement(FractionElement element) { }

	private void SelectPanelState() { }

	public void Setup() { }

	private void UpdateValues() { }

	[UsedImplicitly]
	public void UpgradeButtonAltClick() { }

	[UsedImplicitly]
	public void UpgradeButtonClick() { }

	private void Upgraded(FractionType fractionType) { }

}

