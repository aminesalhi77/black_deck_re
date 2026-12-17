namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class OffersPanel : BaseElement
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass12_0
	{
		[Nullable(0)]
		public string offerId; //Field offset: 0x10

		public <>c__DisplayClass12_0() { }

		[NullableContext(0)]
		internal bool <GetOfferPosition>b__0(DynamicElement<OfferDynamicPanel, OfferDynamic> e) { }

	}

	private const int OfferwallPadding = 237; //Field offset: 0x0
	private const int EmptyStatePadding = 2; //Field offset: 0x0
	[SerializeField]
	private OfferDynamicGrid offerDynamicGrid; //Field offset: 0x30
	[SerializeField]
	private RectTransform emptyStateRect; //Field offset: 0x38
	[SerializeField]
	private OfferDynamicPanel offerPanel; //Field offset: 0x40
	[SerializeField]
	private GameObject offerwallPanel; //Field offset: 0x48
	private IFeatureOffers _featureOffers; //Field offset: 0x50
	private IFeatureRank _featureRank; //Field offset: 0x58
	private SourceType _source; //Field offset: 0x60
	private List<OfferDynamic> _offers; //Field offset: 0x68

	public OffersPanel() { }

	[CompilerGenerated]
	[NullableContext(0)]
	private OfferDynamic <UpdateActiveOffers>b__13_0(IDataOfferActive o) { }

	public Nullable<Vector2> GetOfferPosition(string offerId) { }

	private void OnBuyOffer(string id, IReadOnlyList<IDataModelItem> items) { }

	public virtual void ResetElement() { }

	public void Setup() { }

	private void UpdateActiveOffers() { }

}

