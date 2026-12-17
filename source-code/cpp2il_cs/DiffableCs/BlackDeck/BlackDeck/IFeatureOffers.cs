namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureOffers : IFeature
{

	public event Action<String, IReadOnlyList`1<IDataModelItem>> OnBuyOffer
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action OnOffersChanged
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public IReadOnlyList<IDataOfferActive> AllOffers
	{
		 get { } //Length: 0
	}

	[CompilerGenerated]
	public void add_OnBuyOffer(Action<String, IReadOnlyList`1<IDataModelItem>> value) { }

	[CompilerGenerated]
	public void add_OnOffersChanged(Action value) { }

	public UniTask BuyOffer(IDataOfferActive offer) { }

	public bool CheckBuyOffer(IDataOfferActive offer) { }

	public void DisableAlert(string id, Action onComplete = null) { }

	public IReadOnlyList<IDataOfferActive> get_AllOffers() { }

	public IReadOnlyList<IDataOfferActive> GetActiveAlertsNoPopUpOffers() { }

	public IReadOnlyList<IDataOfferActive> GetActiveAlertsProgressNoPopUpOffers() { }

	public IEnumerable<IDataOfferActive> GetActiveCardSkinOffers() { }

	[NullableContext(2)]
	public IDataOfferActive GetActiveGrowthFundOffer(OfferDisplayArea displayArea) { }

	public IReadOnlyList<IDataOfferActive> GetActiveOffers() { }

	public int GetCalendarClaimAlerts() { }

	public IReadOnlyList<IDataOfferActive> GetGuildLobbyIconOffers() { }

	public IOfferConfig GetHeadGroupOfferConfig(IOfferConfig offerConfig) { }

	public IDataOfferActive GetLoginCalendarOfferAvailable(IDataOfferActive offer) { }

	public TimeSpan GetLoginCalendarRewardNextLeftTime() { }

	public DateTime GetLoginCalendarRewardNextTime() { }

	public IReadOnlyList<IDataOfferActive> GetMainMenuIconOffers() { }

	public IReadOnlyList<IOfferConfig> GetOtherGroupOfferConfigs(IOfferConfig offerConfig) { }

	public IReadOnlyList<IDataOfferActive> GetOtherGroupOffers(IDataOfferActive offer, bool isIncludeSelf = false) { }

	public IReadOnlyList<IDataOfferInactive> GetOtherGroupOffers(IDataOfferInactive offer, bool isIncludeSelf = false) { }

	public IEnumerable<IDataSegment> GetPlayerSegments(Func<IDataSegment, Boolean> predicate) { }

	public IReadOnlyList<IDataOfferActive> GetShopOffers() { }

	public bool IsActiveOffer(IOfferConfig config, IDataOfferActive active) { }

	public bool IsActiveSkinOffer(IConfigCardSkin configCardSkin) { }

	public bool IsAlertEnable(IDataOfferActive offer) { }

	[CompilerGenerated]
	public void remove_OnBuyOffer(Action<String, IReadOnlyList`1<IDataModelItem>> value) { }

	[CompilerGenerated]
	public void remove_OnOffersChanged(Action value) { }

	public UniTask RemoveFlashOffer(IDataOfferActive offer) { }

	public void SetEquipmentsAsMultiSelectAttributes(IReadOnlyList<IDataModelItem> items) { }

	public void SetEquipmentsAsRandomSecondaryAttributes(IReadOnlyList<IDataModelItem> items) { }

	public void ShowOfferPopUp(IDataOfferActive progress, SourceType source, bool isAutoOpen, WindowOpenWhen condition = 1) { }

	public UniTask ShowOffers(bool isLogin, OfferDisplayArea displayArea) { }

}

