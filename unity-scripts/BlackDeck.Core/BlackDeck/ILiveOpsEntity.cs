namespace BlackDeck;

public interface ILiveOpsEntity
{
	string Id { get; }

	int Score { get; }

	int Rank { get; }

	string Avatar { get; }

	string Name { get; }

	int Position { get; }

	bool Subscription { get; }

	long UpdateTime { get; }
}
