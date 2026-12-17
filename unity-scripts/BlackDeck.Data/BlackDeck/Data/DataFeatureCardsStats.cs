using System.Collections.Generic;

namespace BlackDeck.Data;

public class DataFeatureCardsStats : DataFeatureBase
{
	private float ModifiedLevel(IDeckCard card, int level)
	{
		return 0f;
	}

	private float MinLevelUpgrade(int configStrength)
	{
		return 0f;
	}

	public BigNumber BaseStrength(int configStrength, IDeckCard card, int level)
	{
		return default;
	}

	public BigNumber GetDeckPower(IEnumerable<IDeckCard> cards, bool includeTransformation = false)
	{
		return default;
	}

	public BigNumber RecalculateDeckPower(ref List<IDeckCard> cards)
	{
		return default;
	}
}
