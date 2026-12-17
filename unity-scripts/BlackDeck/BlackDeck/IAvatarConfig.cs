using System;

namespace BlackDeck;

public interface IAvatarConfig
{
	int Id { get; }

	DateTime UnlockTime { get; }

	bool IsAvailable(DateTime current);
}
