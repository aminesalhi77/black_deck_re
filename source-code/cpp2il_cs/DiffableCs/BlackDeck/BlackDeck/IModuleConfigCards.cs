namespace BlackDeck;

[NullableContext(1)]
public interface IModuleConfigCards
{

	public IReadOnlyList<IConfigCard> GetCardsConfigs
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IConfigCard> get_GetCardsConfigs() { }

	public IConfigCard GetCardData(string id) { }

	public IConfigCard GetCardDataByLowerId(string id) { }

	public IConfigCard GetTowerSpecialUnitCardData(string id) { }

	public IConfigCard GetTransformationCardData(string id) { }

	public bool IsHideUI(IConfigCard configCard) { }

	public bool IsShowSpecialCardInfo(IConfigCard configCard) { }

}

