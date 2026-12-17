namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
[PoolIgnore]
public class FuseSubCard : CardBaseUI, IFuseSubCard
{
	[CompilerGenerated]
	private static Action<FuseSubCard> OnSelectSubFuse; //Field offset: 0x0
	[SerializeField]
	[Space]
	private PanelCardRarity panelCardRarity; //Field offset: 0x90
	[SerializeField]
	[Space]
	private StarsPanel stars; //Field offset: 0x98
	[SerializeField]
	private TextMeshProUGUI levelText; //Field offset: 0xA0
	[SerializeField]
	[Space]
	private GameObject alert; //Field offset: 0xA8
	[SerializeField]
	private GameObject loop; //Field offset: 0xB0
	[SerializeField]
	[Space]
	private SwapStateButton swapStateButton; //Field offset: 0xB8
	[SerializeField]
	[Space]
	private Material grayMaterial; //Field offset: 0xC0
	[SerializeField]
	[Space]
	private CanvasGroup cardLightGold; //Field offset: 0xC8
	[CompilerGenerated]
	private IConfigFuseCard <MainFuseConfig>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	private IConfigFuseCard <MyFuseConfig>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	private IDeckCard <Card>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	private int <SlotIndex>k__BackingField; //Field offset: 0xE8
	private IFeatureFuse _featureFuse; //Field offset: 0xF0
	private FuseCardStatus _status; //Field offset: 0xF8
	private Sequence _effectTween; //Field offset: 0x100
	private bool _isLight; //Field offset: 0x108
	private Tween _lightTween; //Field offset: 0x110

	public static event Action<FuseSubCard> OnSelectSubFuse
	{
		[CompilerGenerated]
		 add { } //Length: 204
		[CompilerGenerated]
		 remove { } //Length: 204
	}

	public private IDeckCard Card
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private IConfigFuseCard MainFuseConfig
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private IConfigFuseCard MyFuseConfig
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private int SlotIndex
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public FuseSubCard() { }

	[CompilerGenerated]
	private bool <CardClick>b__34_0(IDeckCard x) { }

	[CompilerGenerated]
	private void <CardClick>b__34_1(IDeckCard card) { }

	[CompilerGenerated]
	private bool <CardClick>b__34_2(IDeckCard x) { }

	[CompilerGenerated]
	private void <CardClick>b__34_3(IDeckCard card) { }

	[CompilerGenerated]
	private bool <CardClick>b__34_4(IDeckCard x) { }

	[CompilerGenerated]
	private void <CardClick>b__34_5(IDeckCard card) { }

	[CompilerGenerated]
	private bool <CardClick>b__34_6(IDeckCard x) { }

	[CompilerGenerated]
	private void <CardClick>b__34_7(IDeckCard card) { }

	[CompilerGenerated]
	private void <SetStateLight>g__Action1|41_0() { }

	[CompilerGenerated]
	private void <SetStateLight>g__Action2|41_1() { }

	[CompilerGenerated]
	public static void add_OnSelectSubFuse(Action<FuseSubCard> value) { }

	public void CardClick() { }

	private void ChangeCardData(IDeckCard card) { }

	private void ChangeStatus(FuseCardStatus status) { }

	[CompilerGenerated]
	public IDeckCard get_Card() { }

	[CompilerGenerated]
	public IConfigFuseCard get_MainFuseConfig() { }

	[CompilerGenerated]
	public IConfigFuseCard get_MyFuseConfig() { }

	[CompilerGenerated]
	public int get_SlotIndex() { }

	public virtual void OnCreate() { }

	protected virtual bool RarityFrameVisible() { }

	[CompilerGenerated]
	public static void remove_OnSelectSubFuse(Action<FuseSubCard> value) { }

	public void Select(bool isSelect) { }

	public void SelectFuse() { }

	[CompilerGenerated]
	private void set_Card(IDeckCard value) { }

	[CompilerGenerated]
	private void set_MainFuseConfig(IConfigFuseCard value) { }

	[CompilerGenerated]
	private void set_MyFuseConfig(IConfigFuseCard value) { }

	[CompilerGenerated]
	private void set_SlotIndex(int value) { }

	private void SetStateLight(bool state) { }

	public void Setup(IConfigFuseCard mainFuseConfig, IConfigFuseCard myFuseConfig, IDeckCard card, FuseCardStatus status, bool isHaseFuse, int slotIndex) { }

	private void UpdateStatus() { }

}

