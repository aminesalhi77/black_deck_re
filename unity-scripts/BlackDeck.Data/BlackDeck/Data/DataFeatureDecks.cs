using System.Collections.Generic;

namespace BlackDeck.Data;

public class DataFeatureDecks : DataFeatureBase
{
	private DataFeatureCardCollection _featureCardCollection;

	public int UnitsPoolCount => 0;

	public int HeroesPoolCount => 0;

	internal override void OnInitialize(IDataContext context)
	{
	}

	public int GetFreeUnitsSlots()
	{
		return 0;
	}

	public int GetFreeHeroSlots()
	{
		return 0;
	}

	public BigNumber GetDeckPower(string deckId)
	{
		return default;
	}

	public IReadOnlyList<IDeckCard> GetDeckCards(string deckId, IReadOnlyList<string> availableCardTags = null)
	{
		return null;
	}

	public IDeckCard GetDeckLeaderCard(string deckId, IReadOnlyList<string> availableCardTags = null)
	{
		return null;
	}

	public bool IsCardMatchingTag(IDeckCard card, IReadOnlyList<string> tags)
	{
		return false;
	}

	private List<IDeckCard> GetCardsMatchingTag(IEnumerable<IDeckCard> cards, IReadOnlyList<string> tags)
	{
		return null;
	}
}
