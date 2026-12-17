using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigWheelOfFortune
{
	IReadOnlyList<IConfigWheelOfFortuneItem> GoldRewards { get; }

	IReadOnlyList<IConfigWheelOfFortuneItem> SilverRewards { get; }

	int GoldSpinPrice { get; }

	int[] FirstSilverRewards { get; }

	int[] FirstGoldRewards { get; }
}
