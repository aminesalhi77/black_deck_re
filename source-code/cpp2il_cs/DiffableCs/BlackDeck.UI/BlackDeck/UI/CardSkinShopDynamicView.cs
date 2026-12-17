namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class CardSkinShopDynamicView : PoolElement
{
	[CompilerGenerated]
	private Action OnFilterTapEvent; //Field offset: 0x50
	[SerializeField]
	private GameObject offerState; //Field offset: 0x58
	[SerializeField]
	private GameObject titleState; //Field offset: 0x60
	[SerializeField]
	private GameObject emptyState; //Field offset: 0x68
	[SerializeField]
	private GameObject titleFilterState; //Field offset: 0x70
	[SerializeField]
	private RectTransform offerRectTransform; //Field offset: 0x78
	[SerializeField]
	private RectTransform titleRectTransform; //Field offset: 0x80
	[SerializeField]
	private RectTransform emptyRectTransform; //Field offset: 0x88
	[SerializeField]
	private CardSkinOfferPanel cardSkinOfferPanel; //Field offset: 0x90
	[SerializeField]
	private FilterStateButton filterButton; //Field offset: 0x98
	[SerializeField]
	private TMP_Text titleText; //Field offset: 0xA0
	private ILocalization _localization; //Field offset: 0xA8

	public event Action OnFilterTapEvent
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public CardSkinShopDynamicView() { }

	[CompilerGenerated]
	public void add_OnFilterTapEvent(Action value) { }

	[NullableContext(2)]
	public float GetHeight(IDataOfferActive offer, bool isTitle) { }

	public virtual void OnCreate() { }

	public void OnFilterTap() { }

	[CompilerGenerated]
	public void remove_OnFilterTapEvent(Action value) { }

	public virtual void ResetElement() { }

	[NullableContext(2)]
	public void Setup(IDataOfferActive offer, bool isTitle, bool isTitleFilter, bool isTitleFilterBorder) { }

}

