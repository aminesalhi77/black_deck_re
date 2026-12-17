namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public sealed class CardSkinsInspectPopUp : BaseWindowWithData<CardSkinsInspectPopUpData>
{
	private const int MaxVisibleElements = 4; //Field offset: 0x0
	[SerializeField]
	[Space]
	private TMP_Text titleText; //Field offset: 0x120
	[SerializeField]
	[Space]
	private EffectScroll scroll; //Field offset: 0x128
	private CardSkinInspectPanel _defaultSkinPanel; //Field offset: 0x130
	private readonly List<CardSkinInspectPanel> _cardSkinInspectPanels; //Field offset: 0x138
	private CardSkinState _skinState; //Field offset: 0x140
	private IAssets _assets; //Field offset: 0x148
	private IFeatureCardSkins _featureCardSkins; //Field offset: 0x150

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public CardSkinsInspectPopUp() { }

	private void CheckScroll() { }

	public virtual WindowType get_WindowType() { }

	private void OnCardSkinChanged() { }

	public virtual void OnCreate() { }

	protected virtual void OnOpen() { }

	protected virtual void ResetWindow() { }

	private void SetupDefaultSkinPanel(CardSkinState skinState) { }

	private void SetupSimpleSkinPanels() { }

	private void SetupSkinsPanels(IReadOnlyList<IConfigCardSkin> cardSkinsConfigs, CardSkinState skinState) { }

}

