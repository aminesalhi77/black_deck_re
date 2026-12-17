using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigFusion
{
	IReadOnlyList<IConfigFuseCard> ConfigFuseCards { get; }

	IConfigFuseCard Get(string id);

	IReadOnlyList<IConfigFuseCard> GetAllMainFuses();

	IReadOnlyList<IConfigFuseCard> GetSubFuses(string id);

	bool HaseFuseWithId(string id);

	IConfigFuseResources GetResources(string fuseId, int slotIndex);
}
