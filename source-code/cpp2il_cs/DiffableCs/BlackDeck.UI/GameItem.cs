//Type is in global namespace

[Nullable(0)]
[NullableContext(1)]
public class GameItem : PoolElement
{
	[SerializeField]
	protected TextMeshProUGUI valueText; //Field offset: 0x50
	[SerializeField]
	protected DownloadImage iconImage; //Field offset: 0x58
	[SerializeField]
	[Space]
	protected RectTransform resourceRect; //Field offset: 0x60
	[SerializeField]
	protected RectTransform mainRect; //Field offset: 0x68
	[SerializeField]
	protected GameObject godsShardState; //Field offset: 0x70
	[SerializeField]
	[Space]
	protected CardFakeUI cardFakeUI; //Field offset: 0x78
	[SerializeField]
	[Space]
	protected List<GameObject> premiumFX; //Field offset: 0x80
	[SerializeField]
	private bool isShadow; //Field offset: 0x88
	protected Nullable<ResourceType> CachedResType; //Field offset: 0x8C
	protected IConfigCard Card; //Field offset: 0x98
	protected IDataModelEquipment Equipment; //Field offset: 0xA0
	protected IConfigCard CardShard; //Field offset: 0xA8
	protected IConfigCard CardShardGods; //Field offset: 0xB0
	protected IConfigCardSkin CardSkin; //Field offset: 0xB8
	protected ArtifactCard EquipmentView; //Field offset: 0xC0
	protected CardSkinItem CardSkinView; //Field offset: 0xC8
	private IFeatureCardCollection _featureCardCollection; //Field offset: 0xD0
	private IFeatureLiveOps _featureLiveOps; //Field offset: 0xD8
	private IFeatureFragmentSummon _featureFragmentSummon; //Field offset: 0xE0
	private IFeatureGods _featureGods; //Field offset: 0xE8
	private IFeatureTrophyRoad _featureTrophyRoad; //Field offset: 0xF0
	private IFeatureSeason _featureSeason; //Field offset: 0xF8
	private IFeatureBattlePass _featureBattlePass; //Field offset: 0x100
	protected IFeatureCardSkins FeatureCardSkins; //Field offset: 0x108
	private DataFeatureResources _dataFeatureResources; //Field offset: 0x110
	private ILootPackage _lootPackage; //Field offset: 0x118
	private CardShard _cardShardView; //Field offset: 0x120
	private Vector2 _resourceSize; //Field offset: 0x128
	private Vector2 _cardSize; //Field offset: 0x130
	private Vector2 _cardSkinSize; //Field offset: 0x138
	private bool _isGodsShardStateNotNull; //Field offset: 0x140
	[CompilerGenerated]
	private IDataModelItem <Item>k__BackingField; //Field offset: 0x148
	[CompilerGenerated]
	private bool <IsShowText>k__BackingField; //Field offset: 0x150

	public bool IsPremiumFX
	{
		 set { } //Length: 224
	}

	public private bool IsShowText
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public IDataModelItem Item
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public GameItem() { }

	[CompilerGenerated]
	public bool get_IsShowText() { }

	[CompilerGenerated]
	public IDataModelItem get_Item() { }

	protected override string GetCardSkinItemPoolTag() { }

	public override void Hide() { }

	public virtual void OnCreate() { }

	public virtual void ResetElement() { }

	public void set_IsPremiumFX(bool value) { }

	[CompilerGenerated]
	private void set_IsShowText(bool value) { }

	[CompilerGenerated]
	protected void set_Item(IDataModelItem value) { }

	private void SetCardSize() { }

	private void SetCardSkinSize() { }

	public override void SetGameItem(IDataModelItem inItem, string text = "") { }

	private void SetResourceSize() { }

	protected void SetSize(Vector2 size) { }

	public override void Show() { }

	public override void ShowInfo(CardInfoPage page = -1) { }

	public void ShowInfo() { }

	public void ShowPossibleLootInfo() { }

	internal void ShowPremiumFx() { }

	public void ShowReceivedLootInfo() { }

	public void ShowText(bool show) { }

}

