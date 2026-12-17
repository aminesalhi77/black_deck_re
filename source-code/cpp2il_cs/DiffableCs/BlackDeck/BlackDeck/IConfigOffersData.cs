namespace BlackDeck;

[NullableContext(1)]
public interface IConfigOffersData
{

	public IReadOnlyList<IOfferConfig> OffersItemsConfigs
	{
		 get { } //Length: 0
	}

	public int PopUpShowCooldownMinutes
	{
		 get { } //Length: 0
	}

	public int ShowAfterPopUps
	{
		 get { } //Length: 0
	}

	public int ShowFirstPopUps
	{
		 get { } //Length: 0
	}

	public int ShowGuildLobbyOffers
	{
		 get { } //Length: 0
	}

	public int ShowMainMenuOffers
	{
		 get { } //Length: 0
	}

	public int ShowSecondPopUps
	{
		 get { } //Length: 0
	}

	public int XpBoostPopupShowCooldownMinutes
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IOfferConfig> get_OffersItemsConfigs() { }

	public int get_PopUpShowCooldownMinutes() { }

	public int get_ShowAfterPopUps() { }

	public int get_ShowFirstPopUps() { }

	public int get_ShowGuildLobbyOffers() { }

	public int get_ShowMainMenuOffers() { }

	public int get_ShowSecondPopUps() { }

	public int get_XpBoostPopupShowCooldownMinutes() { }

	public IOfferConfig GetConfig(string id) { }

	public IOfferConfig GetConfigByProductId(string id) { }

	public IReadOnlyList<IOfferConfig> GetEventOffers() { }

	public string GetOfferIdByProductId(string productId) { }

	public void Initialize() { }

	public bool IsConfig(string id) { }

	public bool IsConfigFromTriggerId(string triggerId) { }

}

