using System;

namespace BlackDeck;

public interface ILoadingTask
{
	string Id { get; }

	float TimeStart { get; }

	float DurationWait { get; }

	float DurationExecute { get; }

	bool Executed { get; }

	bool Complete { get; }

	Exception? Exception { get; }
}
