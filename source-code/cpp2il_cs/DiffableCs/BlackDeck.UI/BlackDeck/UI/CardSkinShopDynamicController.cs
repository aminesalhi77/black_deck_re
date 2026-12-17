namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(2)]
public class CardSkinShopDynamicController : ICustomCellSize
{
	[CompilerGenerated]
	private readonly IDataOfferActive <Offer>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly bool <IsTitle>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly bool <IsTitleFilter>k__BackingField; //Field offset: 0x19
	[CompilerGenerated]
	private readonly bool <IsTitleFilterBorder>k__BackingField; //Field offset: 0x1A
	[CompilerGenerated]
	private readonly float <CellSize>k__BackingField; //Field offset: 0x1C

	public override float CellSize
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool IsTitle
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool IsTitleFilter
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool IsTitleFilterBorder
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IDataOfferActive Offer
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[NullableContext(1)]
	public CardSkinShopDynamicController(CardSkinShopDynamicView cardSkinShopDynamicView, IDataOfferActive offer, bool isTitle = false, bool isTitleFilter = false, bool isTitleFilterBorder = false) { }

	[CompilerGenerated]
	public override float get_CellSize() { }

	[CompilerGenerated]
	public bool get_IsTitle() { }

	[CompilerGenerated]
	public bool get_IsTitleFilter() { }

	[CompilerGenerated]
	public bool get_IsTitleFilterBorder() { }

	[CompilerGenerated]
	public IDataOfferActive get_Offer() { }

}

