namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public sealed class CardSkinSacrificePopUp : BaseWindowWithData<CardSkinSacrificePopUpData>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass20_0
	{
		[Nullable(0)]
		public IConfigCardSkin skinsConfig; //Field offset: 0x10
		[Nullable(0)]
		public CardSkinSacrificePopUp <>4__this; //Field offset: 0x18

		public <>c__DisplayClass20_0() { }

		internal void <OnOpen>b__0() { }

	}

	private const int DefaultScrollLayoutHeight = 1000; //Field offset: 0x0
	private const int HeightWithResourcePanel = 890; //Field offset: 0x0
	private const int SkinsInRow = 3; //Field offset: 0x0
	private const string ReturnAmountFormat = "+{0}"; //Field offset: 0x0
	private const int HeightWithoutResourcePanel = 730; //Field offset: 0x0
	[SerializeField]
	[Space]
	private TMP_Text resetDescriptionText; //Field offset: 0x120
	[SerializeField]
	[Space]
	private EffectScroll scroll; //Field offset: 0x128
	[SerializeField]
	private LayoutElement scrollLayoutElement; //Field offset: 0x130
	[SerializeField]
	private RectTransform skinsPanelRect; //Field offset: 0x138
	[SerializeField]
	[Space]
	private GameObject dontShowCheckState; //Field offset: 0x140
	[SerializeField]
	[Space]
	private GameObject resourcesPanelInfoState; //Field offset: 0x148
	[SerializeField]
	[Space]
	private ResourcePanel[] resourcePanels; //Field offset: 0x150
	private bool _dontShowValue; //Field offset: 0x158
	private readonly List<CardSkinItem> _cardSkinItems; //Field offset: 0x160
	private IAssets _assets; //Field offset: 0x168
	private ILocalization _localization; //Field offset: 0x170
	private IFeatureCardSkins _featureCardSkins; //Field offset: 0x178

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public CardSkinSacrificePopUp() { }

	private void CardSkinButtonAction(IConfigCardSkin cardSkin) { }

	public virtual WindowType get_WindowType() { }

	public void OkTap() { }

	public virtual void OnCreate() { }

	public void OnDontShowTap() { }

	protected virtual void OnOpen() { }

	protected virtual void ResetWindow() { }

	private void SetupReturnResources() { }

	private void UpdateDontShowValue() { }

}

