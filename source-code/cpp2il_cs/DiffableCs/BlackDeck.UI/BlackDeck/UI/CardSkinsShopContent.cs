namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class CardSkinsShopContent : BaseElement
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IDataOfferActive, Boolean> <>9__16_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<IDataOfferActive, Boolean> <>9__16_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <UpdateOffers>b__16_0(IDataOfferActive o) { }

		[NullableContext(0)]
		internal bool <UpdateOffers>b__16_1(IDataOfferActive o) { }

	}

	[SerializeField]
	private CardSkinShopDynamicGrid cardSkinShopDynamicGrid; //Field offset: 0x30
	[SerializeField]
	private RectTransform shopPacksRoot; //Field offset: 0x38
	private IUI _ui; //Field offset: 0x40
	private IFeatureOffers _featureOffers; //Field offset: 0x48
	private IFeatureCardSkins _featureCardSkins; //Field offset: 0x50
	private IFeatureShopPacks _featureShopPacks; //Field offset: 0x58
	private IFeatureTimer _featureTimer; //Field offset: 0x60
	[Nullable(2)]
	private CardSkinShopDynamicView _cardSkinDynamicView; //Field offset: 0x68
	private readonly List<CardSkinShopDynamicController> _cardSkinControllers; //Field offset: 0x70
	private CardSkinsFilterWindowData _cardSkinsFilterWindowData; //Field offset: 0x78
	private readonly List<IPoolElement> _dynamicElements; //Field offset: 0x80
	private IConfigShop _configShop; //Field offset: 0x88
	private DateTime _refreshTime; //Field offset: 0x90

	public CardSkinsShopContent() { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <GetShopPacks>b__22_0(IConfigShopPack x) { }

	private bool CheckFilter(IDataOfferActive offer) { }

	private IEnumerable<IConfigShopPack> GetShopPacks() { }

	public virtual void OnCreate() { }

	private void OnFilterApply(int type, int faction, int tribe, int rarity) { }

	private void OnFilterTap() { }

	private void RefreshProducts() { }

	public virtual void ResetElement() { }

	public void Setup() { }

	private void SetupProducts(IEnumerable<IConfigShopPack> packsConfig) { }

	private void SetupTimer() { }

	private void UpdateOffers() { }

	private void UpdateTimer() { }

}

