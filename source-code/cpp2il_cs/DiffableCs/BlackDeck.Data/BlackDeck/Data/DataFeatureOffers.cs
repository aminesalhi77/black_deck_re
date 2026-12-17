namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
public class DataFeatureOffers : DataFeatureBase
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IOfferConfig, Int32> <>9__6_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal int <GetOtherGroupOfferConfigs>b__6_0(IOfferConfig o) { }

	}

	private DataFeatureTimer _dataFeatureTimer; //Field offset: 0x20

	public IReadOnlyList<IDataOfferActive> AllOffers
	{
		 get { } //Length: 280
	}

	public DataFeatureOffers() { }

	public IReadOnlyList<IDataOfferActive> get_AllOffers() { }

	public IReadOnlyList<IOfferConfig> GetOtherGroupOfferConfigs(IOfferConfig offerConfig) { }

	public List<IDataOfferActive> GetOtherGroupOffers(IDataOfferActive offer, bool isIncludeSelf = false) { }

	public List<IDataOfferInactive> GetOtherGroupOffers(IDataOfferInactive offer, bool isIncludeSelf = false) { }

	public static List<IDataOfferActive> GetOtherGroupOffers(IEnumerable<IDataOfferActive> activeOffers, IDataOfferActive offer, bool isIncludeSelf = false) { }

	public bool IsActiveOffer(IOfferConfig config, IDataOfferActive active) { }

	internal virtual void OnInitialize(IDataContext context) { }

	private static int SortComparison(IDataOfferActive offer1, IDataOfferActive offer2) { }

}

