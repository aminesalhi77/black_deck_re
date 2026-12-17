using System.Collections.Generic;

namespace BlackDeck;

public abstract class BaseResult : IDataRequestResult
{
	public readonly List<IDataEventBase> Events;

	IReadOnlyList<IDataEventBase> IDataRequestResult.Events => null;
}
