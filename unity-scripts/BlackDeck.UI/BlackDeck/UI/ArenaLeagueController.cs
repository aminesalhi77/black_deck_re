namespace BlackDeck.UI;

public sealed class ArenaLeagueController
{
	public IConfigArenaLeague ConfigArenaLeague { get; }

	public bool IsBgState { get; }

	public ArenaLeagueController(IConfigArenaLeague configArenaLeague, bool isBgState = false)
	{
	}
}
