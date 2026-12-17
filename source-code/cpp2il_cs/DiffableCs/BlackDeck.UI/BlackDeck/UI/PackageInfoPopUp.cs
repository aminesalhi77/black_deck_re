namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class PackageInfoPopUp : AnimationTopBarBaseWindow<PackageInfoData>, ISubWindow
{
	[SerializeField]
	private RectTransform panelParent; //Field offset: 0x140
	[SerializeField]
	private GameObject claimButton; //Field offset: 0x148
	[SerializeField]
	private GameObject buyButton; //Field offset: 0x150
	[SerializeField]
	private GameObject okButton; //Field offset: 0x158
	[SerializeField]
	private TextMeshProUGUI buyButtonText; //Field offset: 0x160
	[SerializeField]
	private TextMeshProUGUI label; //Field offset: 0x168
	[SerializeField]
	private SliderPanel limitSlider; //Field offset: 0x170
	[SerializeField]
	[Space]
	private TMP_Text lockButtonLabel; //Field offset: 0x178
	[SerializeField]
	private TimerBarUI lockTimer; //Field offset: 0x180
	[SerializeField]
	private GameObject timeState; //Field offset: 0x188
	[SerializeField]
	private GameObject lockButton; //Field offset: 0x190
	[SerializeField]
	private AdBubbleTimerReduce adBubble; //Field offset: 0x198
	[SerializeField]
	private ConditionButton conditionButton; //Field offset: 0x1A0
	private IAssets _assets; //Field offset: 0x1A8
	private IModuleConfigCards _cards; //Field offset: 0x1B0
	private IFeaturePackage _featurePackage; //Field offset: 0x1B8
	private IFeatureShopPacks _featureShopPacks; //Field offset: 0x1C0
	private IFeatureRewards _featureRewards; //Field offset: 0x1C8
	private IFeatureTimer _featureTimer; //Field offset: 0x1D0
	private IFeatureAdRewards _featureAdRewards; //Field offset: 0x1D8
	private IFeatureCardSkins _featureCardSkins; //Field offset: 0x1E0
	private UniTask _adRewardTask; //Field offset: 0x1E8
	private PoolElement _contentPanel; //Field offset: 0x1F8
	private readonly List<LootItem> _lootItems; //Field offset: 0x200
	private int _amount; //Field offset: 0x208

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public PackageInfoPopUp() { }

	[CompilerGenerated]
	private void <OnAdBubbleClick>b__42_0(bool isSuccess) { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <SetupSlider>b__43_0(IDataModelShopPack x) { }

	private IReadOnlyList<IDataModelItem> GenerateLoot(int count) { }

	public virtual WindowType get_WindowType() { }

	private bool IsAdBubbleAvailable() { }

	public void OnAdBubbleClick() { }

	public virtual void OnBack() { }

	public void OnButtonClick() { }

	public void OnCloseClick() { }

	public virtual void OnCreate() { }

	protected virtual void OnOpen() { }

	private void OnTimerUpdate() { }

	private void OnValueChangedHandler(int value) { }

	protected virtual void ResetWindow() { }

	private void SetTopPanel(IReadOnlyList<IDataModelItem> loots) { }

	private void Setup() { }

	private void Setup(int amount) { }

	private void SetupCard() { }

	private void SetupItem() { }

	private void SetupLockState() { }

	private void SetupLoot() { }

	private void SetupPackage() { }

	private void SetupSlider(int count) { }

	private void State(int count) { }

}

