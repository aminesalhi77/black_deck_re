namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public sealed class UniversalShopWindow : BaseWindowWithData<UniversalShopWindowData>, ITopPanelWindow, IAnalyticsWindow
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IConfigShopPack, ResourceType> <>9__29_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<ResourceType, Boolean> <>9__29_1; //Field offset: 0x10
		[Nullable(0)]
		public static Func<IConfigShopPack, String> <>9__29_2; //Field offset: 0x18
		[Nullable(0)]
		public static Func<String, Boolean> <>9__29_3; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal ResourceType <SetupTopPanel>b__29_0(IConfigShopPack x) { }

		internal bool <SetupTopPanel>b__29_1(ResourceType x) { }

		[NullableContext(0)]
		internal string <SetupTopPanel>b__29_2(IConfigShopPack x) { }

		[NullableContext(0)]
		internal bool <SetupTopPanel>b__29_3(string x) { }

	}

	private const int MaxTopPanelElements = 2; //Field offset: 0x0
	[SerializeField]
	[Space]
	private TopPanel topPanel; //Field offset: 0x120
	[SerializeField]
	private RectTransform packsContainer; //Field offset: 0x128
	[SerializeField]
	[Space]
	private TMP_Text timerLabel; //Field offset: 0x130
	[SerializeField]
	private TMP_Text headerLabel; //Field offset: 0x138
	[SerializeField]
	private TMP_Text timerNameLabel; //Field offset: 0x140
	[SerializeField]
	[Space]
	private DownloadImage baner; //Field offset: 0x148
	[SerializeField]
	private DownloadImage background; //Field offset: 0x150
	[SerializeField]
	[Space]
	private RectTransform infoRect; //Field offset: 0x158
	[SerializeField]
	private GameObject timerPanel; //Field offset: 0x160
	[SerializeField]
	[Space]
	private GameObject findButtonState; //Field offset: 0x168
	[SerializeField]
	private DownloadImage findButtonIcon; //Field offset: 0x170
	private readonly List<IPoolElement> _dynamicElements; //Field offset: 0x178
	private IFeatureTimer _featureTimer; //Field offset: 0x180
	private IFeatureShopPacks _featureShopPacks; //Field offset: 0x188
	private IFeatureLiveOps _featureLiveOps; //Field offset: 0x190
	private IConfigShop _configShop; //Field offset: 0x198
	private DateTime _refreshTime; //Field offset: 0x1A0

	public override IReadOnlyDictionary<String, Object> ScreenShowAnalytics
	{
		 get { } //Length: 212
	}

	public override ITopPanel TopPanel
	{
		 get { } //Length: 8
	}

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public UniversalShopWindow() { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <GetShopPacks>b__35_0(IConfigShopPack x) { }

	private void FeatureLiveOpsOnOnLiveOpsStatusChanged(string id) { }

	public override IReadOnlyDictionary<String, Object> get_ScreenShowAnalytics() { }

	public override ITopPanel get_TopPanel() { }

	public virtual WindowType get_WindowType() { }

	private IEnumerable<IConfigShopPack> GetShopPacks() { }

	public virtual void OnCreate() { }

	public void OnFindButtonClick() { }

	public void OnInfoButtonClick() { }

	protected virtual void OnOpen() { }

	private void RefreshProducts() { }

	protected virtual void ResetWindow() { }

	private void SetupFindButton() { }

	private void SetupProducts(IEnumerable<IConfigShopPack> packsConfig) { }

	private void SetupTimer() { }

	private void SetupTopPanel() { }

	private void UpdateTimer() { }

}

