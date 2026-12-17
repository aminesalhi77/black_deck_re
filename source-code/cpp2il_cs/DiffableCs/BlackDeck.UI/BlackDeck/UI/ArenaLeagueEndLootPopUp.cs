namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class ArenaLeagueEndLootPopUp : BaseWindow
{
	[SerializeField]
	[Space]
	private TMP_Text labelText; //Field offset: 0x118
	[SerializeField]
	private DownloadImage chestImage; //Field offset: 0x120
	[SerializeField]
	private ParticleSystem chestImageFx; //Field offset: 0x128
	[SerializeField]
	private Transform claimButtonTransform; //Field offset: 0x130
	[SerializeField]
	[Space]
	private LootPanelWithoutScroll lootPanel; //Field offset: 0x138
	private IReadOnlyList<IDataModelItem> _items; //Field offset: 0x140
	private Action _claimedCallback; //Field offset: 0x148
	private IFeatureResources _featureResources; //Field offset: 0x150
	private IFeaturePackage _featurePackage; //Field offset: 0x158

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public ArenaLeagueEndLootPopUp() { }

	public virtual WindowType get_WindowType() { }

	public void OnClaimTap() { }

	protected virtual void OnClose() { }

	public virtual void OnCreate() { }

	protected virtual void ResetWindow() { }

	public void Setup(LeagueReward reward, ILootPackage lootPackage, Action claimedCallback = null) { }

}

