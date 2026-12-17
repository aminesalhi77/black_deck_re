namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class AutoGrindingResultWindow : BaseWindowWithData<AutoGrindingResultWindowData>
{
	[SerializeField]
	[Space]
	private TMP_Text battleCountText; //Field offset: 0x120
	[SerializeField]
	private TMP_Text staminaCountText; //Field offset: 0x128
	[SerializeField]
	private TMP_Text winsText; //Field offset: 0x130
	[SerializeField]
	private TMP_Text losesText; //Field offset: 0x138
	[SerializeField]
	private SubscribeButton subscribeButton; //Field offset: 0x140
	[SerializeField]
	private XPBoostMapButton xpBoostButton; //Field offset: 0x148
	[SerializeField]
	[Space]
	private RectTransform cardsRect; //Field offset: 0x150
	[SerializeField]
	private RectTransform lootRect; //Field offset: 0x158
	[SerializeField]
	[Space]
	private EffectScroll cardScrollView; //Field offset: 0x160
	[SerializeField]
	[Space]
	private EffectScroll lootScrollView; //Field offset: 0x168
	[SerializeField]
	private GameObject noLoot; //Field offset: 0x170
	[SerializeField]
	private string winsLosesFormat; //Field offset: 0x178
	[SerializeField]
	[Space]
	private GameObject[] disabledInstantBattlesOptions; //Field offset: 0x180
	private IFeatureAutoGrinding _featureAutoGrinding; //Field offset: 0x188
	private IFeatureMail _featureMail; //Field offset: 0x190
	private GameMode _gameModeType; //Field offset: 0x198
	private bool _isInstantBattles; //Field offset: 0x19C
	private ResourceType _energyResourceType; //Field offset: 0x1A0
	private readonly List<UpgradeCardAfterBattleUI> _cards; //Field offset: 0x1A8
	private readonly List<PoolElement> _loots; //Field offset: 0x1B0

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public AutoGrindingResultWindow() { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <SetupUpgradeCards>b__25_0(IDeckCard card) { }

	protected virtual void AfterOpen() { }

	private void ClearCards() { }

	private void ClearLoot() { }

	public virtual WindowType get_WindowType() { }

	public void OnOkButtonClick() { }

	protected virtual void OnOpen() { }

	protected virtual void ResetWindow() { }

	private void SetupLoot() { }

	private void SetupUpgradeCards() { }

}

