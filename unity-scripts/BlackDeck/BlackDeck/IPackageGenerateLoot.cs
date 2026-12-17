using System.Collections.Generic;

namespace BlackDeck;

public interface IPackageGenerateLoot
{
	IReadOnlyList<IDataModelItem> Loot { get; }
}
