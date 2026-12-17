using System.Collections.Generic;

namespace BlackDeck;

public interface ILootPackages
{
	IReadOnlyList<ILootPackage> LootPackageConfigs { get; }

	ILootPackage Get(string id);
}
