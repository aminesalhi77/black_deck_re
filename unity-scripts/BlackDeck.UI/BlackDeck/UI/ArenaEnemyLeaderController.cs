namespace BlackDeck.UI;

public class ArenaEnemyLeaderController
{
	private readonly ArenaPlayerInfoUpdater _enemyProfileUpdater;

	private readonly GuildInfoUpdater _guildInfoUpdater;

	private readonly int _position;

	private readonly bool _isPlayer;

	public IDataModelArenaPlayer EnemyProfile => null;

	public NetworkGuildInfo GuildInfo => null;

	public int Position => 0;

	public bool IsPlayer => false;

	public ArenaEnemyLeaderController(IDataModelArenaPlayer enemyProfile, NetworkGuildInfo guildInfo, int position, bool isPlayer)
	{
	}

	~ArenaEnemyLeaderController()
	{
	}
}
