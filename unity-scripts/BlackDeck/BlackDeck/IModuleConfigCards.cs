using System.Collections.Generic;

namespace BlackDeck;

public interface IModuleConfigCards
{
	IReadOnlyList<IConfigCard> GetCardsConfigs { get; }

	IConfigCard GetCardData(string id);

	IConfigCard GetCardDataByLowerId(string id);

	IConfigCard GetTowerSpecialUnitCardData(string id);

	IConfigCard GetTransformationCardData(string id);

	bool IsShowSpecialCardInfo(IConfigCard configCard);

	bool IsHideUI(IConfigCard configCard);
}
