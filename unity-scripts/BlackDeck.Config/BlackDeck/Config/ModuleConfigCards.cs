using System.Collections.Generic;

namespace BlackDeck.Config;

internal class ModuleConfigCards : IModuleConfigCards
{
	private readonly IConfigGlobal _configGlobal;

	private readonly string _simpleCardInfoTag;

	private readonly string _hideUiTag;

	private readonly Dictionary<string, IConfigCard> _cardsById;

	private readonly Dictionary<string, IConfigCard> _cardsByLowerId;

	private readonly Dictionary<string, IConfigCard> _bossesById;

	private readonly Dictionary<string, IConfigCard> _heroesById;

	private readonly Dictionary<string, IConfigCard> _unitsById;

	private readonly Dictionary<string, IConfigCard> _campaignSpecialUnitsById;

	private readonly Dictionary<string, IConfigCard> _towerSpecialUnitsId;

	private readonly Dictionary<string, IConfigCard> _transformationsById;

	private readonly Dictionary<string, IConfigCard> _godsById;

	private readonly Dictionary<string, IConfigCard> _altarsById;

	private readonly List<IConfigCard> _configCards;

	public IReadOnlyList<IConfigCard> GetCardsConfigs => null;

	public ModuleConfigCards(ref IConfigGlobal configGlobal)
	{
	}

	private void SetCards()
	{
	}

	private void AddCardData(Dictionary<string, IConfigCard> dictionary, IReadOnlyList<IConfigCard> cards)
	{
	}

	public IConfigCard GetCardData(string id)
	{
		return null;
	}

	public IConfigCard GetCardDataByLowerId(string id)
	{
		return null;
	}

	public IConfigCard GetTowerSpecialUnitCardData(string id)
	{
		return null;
	}

	public IConfigCard GetTransformationCardData(string id)
	{
		return null;
	}

	public bool IsShowSpecialCardInfo(IConfigCard configCard)
	{
		return false;
	}

	public bool IsHideUI(IConfigCard configCard)
	{
		return false;
	}

	private IConfigCard GetCardDataByListDictionary(IReadOnlyDictionary<string, IConfigCard> dictionary, string id)
	{
		return null;
	}
}
