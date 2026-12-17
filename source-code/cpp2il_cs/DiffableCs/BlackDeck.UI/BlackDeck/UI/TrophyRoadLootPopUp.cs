namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class TrophyRoadLootPopUp : BaseWindowWithData<TrophyRoadLootPopUpData>
{
	private const string localizationKey = "PopUps.TrophyRoad"; //Field offset: 0x0
	[SerializeField]
	private GameItemLabel lootLabel; //Field offset: 0x120
	[SerializeField]
	private RectTransform panelParent; //Field offset: 0x128
	[Header("Action panel")]
	[SerializeField]
	[Space]
	private GameObject levelLockButtonState; //Field offset: 0x130
	[SerializeField]
	private TrophyRoadLevelItem levelItem; //Field offset: 0x138
	private ILocalization _localization; //Field offset: 0x140
	private IAssets _assets; //Field offset: 0x148
	private IUI _ui; //Field offset: 0x150
	private IModuleConfigCards _cards; //Field offset: 0x158
	private IFeaturePossibleLoot _featurePossibleLoot; //Field offset: 0x160
	private IFeatureRewards _featureRewards; //Field offset: 0x168
	private PoolElement _contentPanel; //Field offset: 0x170

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public TrophyRoadLootPopUp() { }

	public virtual WindowType get_WindowType() { }

	public virtual void OnCreate() { }

	public void OnLockClick() { }

	protected virtual void OnOpen() { }

	public virtual void ResetElement() { }

	private void SetupCard() { }

	private void SetupItem() { }

	private void SetupPackage() { }

}

