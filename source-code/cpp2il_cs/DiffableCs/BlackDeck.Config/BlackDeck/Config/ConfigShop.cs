namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ConfigShop", menuName = "ScriptableObject/Shop/ConfigShop")]
[Nullable(0)]
[NullableContext(1)]
public class ConfigShop : BaseConfig, IConfigShop
{
	[FromCsv("ShopId")]
	[SerializeField]
	private string shopId; //Field offset: 0x18
	[FromCsv("ShopBackground")]
	[SerializeField]
	private string background; //Field offset: 0x20
	[FromCsv("ShopBanner")]
	[SerializeField]
	private string banner; //Field offset: 0x28
	[FromCsv("ShopIcon")]
	[SerializeField]
	private string icon; //Field offset: 0x30
	[SerializeField]
	private List<ResourceType> topPanelResources; //Field offset: 0x38
	[FromCsv("ShopRefreshTime")]
	[SerializeField]
	private int refreshTime; //Field offset: 0x40
	[SerializeField]
	private List<ShopPackConfig> products; //Field offset: 0x48
	[SerializeField]
	private bool isFindButtonEnabled; //Field offset: 0x50
	[SerializeField]
	private string findButtonIcon; //Field offset: 0x58
	[SerializeField]
	private ResourceType findButtonResourceType; //Field offset: 0x60
	[SerializeField]
	[Space]
	public bool isAutoUpdateFromCSV; //Field offset: 0x64

	public override string Background
	{
		 get { } //Length: 8
	}

	public override string Banner
	{
		 get { } //Length: 8
	}

	public override string FindButtonIcon
	{
		 get { } //Length: 8
	}

	public override ResourceType FindButtonResourceType
	{
		 get { } //Length: 8
	}

	public override string Icon
	{
		 get { } //Length: 8
	}

	public override string Id
	{
		 get { } //Length: 8
	}

	public override bool IsFindButtonEnabled
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<IConfigShopPack> Packs
	{
		 get { } //Length: 8
	}

	public override int RefreshTime
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<ResourceType> TopPanelResources
	{
		 get { } //Length: 8
	}

	public ConfigShop() { }

	public override string get_Background() { }

	public override string get_Banner() { }

	public override string get_FindButtonIcon() { }

	public override ResourceType get_FindButtonResourceType() { }

	public override string get_Icon() { }

	public override string get_Id() { }

	public override bool get_IsFindButtonEnabled() { }

	public override IReadOnlyList<IConfigShopPack> get_Packs() { }

	public override int get_RefreshTime() { }

	public override IReadOnlyList<ResourceType> get_TopPanelResources() { }

}

