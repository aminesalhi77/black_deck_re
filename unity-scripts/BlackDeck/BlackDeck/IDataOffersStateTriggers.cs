using System;

namespace BlackDeck;

public interface IDataOffersStateTriggers
{
	string? Id { get; }

	DateTime Trigger { get; }
}
