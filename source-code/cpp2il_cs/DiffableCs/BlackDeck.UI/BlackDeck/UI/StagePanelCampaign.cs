namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class StagePanelCampaign : PoolElement
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IDeckCard, Boolean> <>9__38_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <SetEnemiesCards>b__38_0(IDeckCard card) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass38_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public List<String> enemiesCards; //Field offset: 0x10
		[Nullable(0)]
		public Func<IDeckCard, Boolean> <>9__1; //Field offset: 0x18

		public <>c__DisplayClass38_0() { }

		[NullableContext(0)]
		internal bool <SetEnemiesCards>b__1(IDeckCard card) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass39_0
	{
		[Nullable(0)]
		public string iconName; //Field offset: 0x10

		public <>c__DisplayClass39_0() { }

		[NullableContext(0)]
		internal bool <SetEquipments>b__0(IDataModelEquipment e) { }

	}

	private const string Localization = "Windows.LevelSelect."; //Field offset: 0x0
	[SerializeField]
	[Space]
	private List<GameObject> itemMode; //Field offset: 0x50
	[SerializeField]
	private List<Image> setBackgrounds; //Field offset: 0x58
	[SerializeField]
	private List<DownloadImage> setIcon; //Field offset: 0x60
	[SerializeField]
	private DownloadImage itemIcon; //Field offset: 0x68
	[SerializeField]
	private Image setBorder; //Field offset: 0x70
	[SerializeField]
	[Space]
	private TMP_Text costText; //Field offset: 0x78
	[SerializeField]
	private TMP_Text stageName; //Field offset: 0x80
	[SerializeField]
	[Space]
	private GameObject stars; //Field offset: 0x88
	[SerializeField]
	private StarController starController; //Field offset: 0x90
	[SerializeField]
	[Space]
	private GameObject block; //Field offset: 0x98
	[SerializeField]
	private GameObject blockBoss; //Field offset: 0xA0
	[SerializeField]
	private GameObject fadeMask; //Field offset: 0xA8
	[SerializeField]
	[Space]
	private DefaultButton button; //Field offset: 0xB0
	[SerializeField]
	[Space]
	private RectTransform iconRectTransform; //Field offset: 0xB8
	[SerializeField]
	[Space]
	private RectTransform cardsRoot; //Field offset: 0xC0
	[SerializeField]
	private GridLayoutGroup cardsGrid; //Field offset: 0xC8
	[SerializeField]
	[Space]
	private GameObject setLootState; //Field offset: 0xD0
	[SerializeField]
	[Space]
	private List<Image> panelBackground; //Field offset: 0xD8
	[SerializeField]
	private List<Sprite> panelBackgroundImages; //Field offset: 0xE0
	[SerializeField]
	[Space]
	private GameObject bossRibbon; //Field offset: 0xE8
	[SerializeField]
	[Space]
	private GameObject selectedState; //Field offset: 0xF0
	[SerializeField]
	[Space]
	private GameObject debugInfoState; //Field offset: 0xF8
	[SerializeField]
	private TMP_Text enemyPowerDebugInfo; //Field offset: 0x100
	private bool _isActive; //Field offset: 0x108
	private Action _action; //Field offset: 0x110
	[CompilerGenerated]
	private int <Id>k__BackingField; //Field offset: 0x118
	private readonly List<StageInfoCardUI> _enemyCards; //Field offset: 0x120
	private bool _isIconEquipment; //Field offset: 0x128
	private List<IDataModelEquipment> _equipments; //Field offset: 0x130
	private IDataModelEquipment _equipment; //Field offset: 0x138
	private bool _isSelected; //Field offset: 0x140

	public private int Id
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public StagePanelCampaign() { }

	private void Clear() { }

	[CompilerGenerated]
	public int get_Id() { }

	public void OnButtonClick() { }

	public void OnIconButtonClick() { }

	public virtual void ResetElement() { }

	[CompilerGenerated]
	private void set_Id(int value) { }

	public void SetAction(Action action) { }

	private void SetActive() { }

	public void SetCost(string text) { }

	public void SetEnemiesCards(List<IDeckCard> cards) { }

	public void SetEquipments(List<IDataModelEquipment> equipments) { }

	public void SetId(int id) { }

	private void SetInactive() { }

	public void SetLabel(string text) { }

	public void SetSelected(bool isSelected) { }

	public void SetStars(int starsCount) { }

	public void SetState(bool state) { }

	private void UpdateDebug(List<IDeckCard> cards) { }

}

