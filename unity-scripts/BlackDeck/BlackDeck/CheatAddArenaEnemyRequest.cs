namespace BlackDeck;

public class CheatAddArenaEnemyRequest : BaseRequest<CheatAddArenaEnemyRequest, CheatAddArenaEnemyResult>
{
	public string EnemyId;

	public NetworkResultArenaInfo Response;
}
