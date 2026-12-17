namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class GuildBossChestClaimedPopUp : BaseWindowWithData<GuildBossChestClaimedWindowData>, IGuildWindow
{
	[SerializeField]
	private GuildBossProgressPanel progressPanel; //Field offset: 0x120
	[SerializeField]
	private TMP_Text label; //Field offset: 0x128
	[SerializeField]
	private DownloadImage image; //Field offset: 0x130
	[SerializeField]
	private DownloadImage additionalIcon; //Field offset: 0x138
	[SerializeField]
	private ParticleSystem particleSystem; //Field offset: 0x140
	[SerializeField]
	private LootPanelWithoutScroll lootPanel; //Field offset: 0x148
	[SerializeField]
	private EffectScroll scroll; //Field offset: 0x150
	[SerializeField]
	private GameObject additionalIconState; //Field offset: 0x158
	[SerializeField]
	private GameObject iconDoubleState; //Field offset: 0x160
	[SerializeField]
	private GameObject doubleState; //Field offset: 0x168
	private IFeaturePackage _featurePackage; //Field offset: 0x170
	private IFeatureRewards _featureRewards; //Field offset: 0x178
	private IReadOnlyList<IDataModelItem> _loot; //Field offset: 0x180

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public GuildBossChestClaimedPopUp() { }

	private void GenerateLoot() { }

	public virtual WindowType get_WindowType() { }

	public virtual void OnCreate() { }

	protected virtual void OnOpen() { }

	protected virtual void ResetWindow() { }

}

