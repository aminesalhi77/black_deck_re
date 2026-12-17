using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigOffersData
{
	int PopUpShowCooldownMinutes { get; }

	int XpBoostPopupShowCooldownMinutes { get; }

	int ShowFirstPopUps { get; }

	int ShowSecondPopUps { get; }

	int ShowAfterPopUps { get; }

	int ShowMainMenuOffers { get; }

	int ShowGuildLobbyOffers { get; }

	IReadOnlyList<IOfferConfig> OffersItemsConfigs { get; }

	bool IsConfig(string id);

	bool IsConfigFromTriggerId(string triggerId);

	IOfferConfig GetConfig(string id);

	IOfferConfig GetConfigByProductId(string id);

	IReadOnlyList<IOfferConfig> GetEventOffers();

	string GetOfferIdByProductId(string productId);

	void Initialize();
}
