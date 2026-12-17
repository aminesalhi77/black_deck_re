using System.Collections.Generic;

namespace BlackDeck.Data;

public class DataFeatureOffers : DataFeatureBase
{
	private DataFeatureTimer _dataFeatureTimer;

	public IReadOnlyList<IDataOfferActive> AllOffers => null;

	internal override void OnInitialize(IDataContext context)
	{
	}

	public List<IDataOfferActive> GetOtherGroupOffers(IDataOfferActive offer, bool isIncludeSelf = false)
	{
		return null;
	}

	public List<IDataOfferInactive> GetOtherGroupOffers(IDataOfferInactive offer, bool isIncludeSelf = false)
	{
		return null;
	}

	public IReadOnlyList<IOfferConfig> GetOtherGroupOfferConfigs(IOfferConfig offerConfig)
	{
		return null;
	}

	public static List<IDataOfferActive> GetOtherGroupOffers(IEnumerable<IDataOfferActive> activeOffers, IDataOfferActive offer, bool isIncludeSelf = false)
	{
		return null;
	}

	private static int SortComparison(IDataOfferActive offer1, IDataOfferActive offer2)
	{
		return 0;
	}

	public bool IsActiveOffer(IOfferConfig config, IDataOfferActive active)
	{
		return false;
	}
}
