namespace BlackDeck.Features;

public class GuildWarBastionInfo : IGuildWarBastionInfo
{
	public NetworkGuildWarAction Action { get; }

	public NetworkGuildWarChampion? Champion { get; }

	public string DeckId { get; }

	public int DeckIndex { get; }

	public int SumAttackPoints { get; }

	public GuildWarBastionInfo(NetworkGuildWarAction action, NetworkGuildWarChampion champion, string deckId, int deckIndex, int sumAttackPoints)
	{
	}

	public GuildWarBastionInfo(NetworkGuildWarChampion champion, string deckId, int deckIndex)
	{
	}
}
