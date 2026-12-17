namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class OfferDynamic : ICustomCellSize
{
	[CompilerGenerated]
	private readonly IDataOfferActive <Offer>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly float <CellSize>k__BackingField; //Field offset: 0x18

	public override float CellSize
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IDataOfferActive Offer
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public OfferDynamic(IDataOfferActive offer, OfferDynamicPanel offerPanel, SourceType source) { }

	[CompilerGenerated]
	public override float get_CellSize() { }

	[CompilerGenerated]
	public IDataOfferActive get_Offer() { }

}

