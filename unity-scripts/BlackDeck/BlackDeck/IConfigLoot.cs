using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigLoot
{
	IReadOnlyList<IGameItemGroup> Groups { get; }

	IGameItemGroup GetGroup(string groupId);
}
