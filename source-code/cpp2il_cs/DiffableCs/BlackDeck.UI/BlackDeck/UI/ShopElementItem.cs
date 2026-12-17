namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class ShopElementItem : PoolElement
{
	[SerializeField]
	private DownloadImage packImage; //Field offset: 0x50
	[SerializeField]
	private GameItem packItem; //Field offset: 0x58
	[SerializeField]
	private CardSkinItem cardSkinItem; //Field offset: 0x60
	[SerializeField]
	private GameObject packImageState; //Field offset: 0x68
	[SerializeField]
	private GameObject packItemState; //Field offset: 0x70
	[SerializeField]
	private GameObject cardSkinState; //Field offset: 0x78
	[SerializeField]
	private CanvasGroup canvasGroup; //Field offset: 0x80
	private IFeatureShopPacks _featureShopPacks; //Field offset: 0x88
	private IFeatureCardSkins _featureCardSkins; //Field offset: 0x90
	private string _packId; //Field offset: 0x98
	private IDataModelItem _lootItem; //Field offset: 0xA0
	[CompilerGenerated]
	private string <SpriteName>k__BackingField; //Field offset: 0xA8

	public CanvasGroup CanvasGroup
	{
		 get { } //Length: 8
	}

	public private string SpriteName
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public ShopElementItem() { }

	public CanvasGroup get_CanvasGroup() { }

	[CompilerGenerated]
	public string get_SpriteName() { }

	public virtual void OnCreate() { }

	public virtual void ResetElement() { }

	[CompilerGenerated]
	private void set_SpriteName(string value) { }

	public void SetupClone(ShopElementItem clone) { }

	public void SetupLoot(IDataModelItem lootItem) { }

	public void SetupPackage(string packId) { }

}

