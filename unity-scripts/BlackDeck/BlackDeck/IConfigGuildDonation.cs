using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigGuildDonation
{
	int LimitChapter { get; }

	int RequestLimit { get; }

	int DonationLimit { get; }

	IReadOnlyList<IDataLootConfig> Loot { get; }
}
