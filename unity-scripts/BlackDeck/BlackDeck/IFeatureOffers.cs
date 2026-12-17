using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;

namespace BlackDeck;

public interface IFeatureOffers : IFeature
{
	IReadOnlyList<IDataOfferActive> AllOffers { get; }

	event Action OnOffersChanged;

	event Action<string, IReadOnlyList<IDataModelItem>> OnBuyOffer;

	UniTask ShowOffers(bool isLogin, DataTypes.OfferDisplayArea displayArea);

	void ShowOfferPopUp(IDataOfferActive progress, DataTypes.SourceType source, bool isAutoOpen, ConfigEnums.WindowOpenWhen condition = ConfigEnums.WindowOpenWhen.OnClosePrevious);

	bool CheckBuyOffer(IDataOfferActive offer);

	UniTask BuyOffer(IDataOfferActive offer);

	UniTask RemoveFlashOffer(IDataOfferActive offer);

	bool IsActiveOffer(IOfferConfig config, IDataOfferActive active);

	IReadOnlyList<IDataOfferActive> GetOtherGroupOffers(IDataOfferActive offer, bool isIncludeSelf = false);

	IReadOnlyList<IDataOfferInactive> GetOtherGroupOffers(IDataOfferInactive offer, bool isIncludeSelf = false);

	IReadOnlyList<IOfferConfig> GetOtherGroupOfferConfigs(IOfferConfig offerConfig);

	IOfferConfig GetHeadGroupOfferConfig(IOfferConfig offerConfig);

	IReadOnlyList<IDataOfferActive> GetActiveOffers();

	IEnumerable<IDataOfferActive> GetActiveCardSkinOffers();

	bool IsActiveSkinOffer(IConfigCardSkin configCardSkin);

	IReadOnlyList<IDataOfferActive> GetActiveAlertsProgressNoPopUpOffers();

	IReadOnlyList<IDataOfferActive> GetActiveAlertsNoPopUpOffers();

	IDataOfferActive? GetActiveGrowthFundOffer(DataTypes.OfferDisplayArea displayArea);

	IReadOnlyList<IDataOfferActive> GetMainMenuIconOffers();

	IReadOnlyList<IDataOfferActive> GetGuildLobbyIconOffers();

	IReadOnlyList<IDataOfferActive> GetShopOffers();

	int GetCalendarClaimAlerts();

	bool IsAlertEnable(IDataOfferActive offer);

	void DisableAlert(string id, Action onComplete = null);

	DateTime GetLoginCalendarRewardNextTime();

	TimeSpan GetLoginCalendarRewardNextLeftTime();

	IDataOfferActive GetLoginCalendarOfferAvailable(IDataOfferActive offer);

	void SetEquipmentsAsMultiSelectAttributes(IReadOnlyList<IDataModelItem> items);

	void SetEquipmentsAsRandomSecondaryAttributes(IReadOnlyList<IDataModelItem> items);

	IEnumerable<IDataSegment> GetPlayerSegments(Func<IDataSegment, bool> predicate);
}
