namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class CheatAddArenaEnemyRequest : BaseRequest<CheatAddArenaEnemyRequest, CheatAddArenaEnemyResult>
{
	public string EnemyId; //Field offset: 0x48
	public NetworkResultArenaInfo Response; //Field offset: 0x50

	public CheatAddArenaEnemyRequest() { }

}

