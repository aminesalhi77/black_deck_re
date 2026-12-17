namespace BlackDeck;

public interface IGuildWarBastionInfo
{
	NetworkGuildWarAction Action { get; }

	NetworkGuildWarChampion? Champion { get; }

	string DeckId { get; }

	int DeckIndex { get; }

	int SumAttackPoints { get; }
}
