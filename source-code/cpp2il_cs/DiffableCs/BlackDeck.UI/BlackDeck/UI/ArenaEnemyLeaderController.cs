namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class ArenaEnemyLeaderController
{
	private readonly ArenaPlayerInfoUpdater _enemyProfileUpdater; //Field offset: 0x10
	private readonly GuildInfoUpdater _guildInfoUpdater; //Field offset: 0x18
	private readonly int _position; //Field offset: 0x20
	private readonly bool _isPlayer; //Field offset: 0x24

	public IDataModelArenaPlayer EnemyProfile
	{
		 get { } //Length: 28
	}

	public NetworkGuildInfo GuildInfo
	{
		 get { } //Length: 28
	}

	public bool IsPlayer
	{
		 get { } //Length: 8
	}

	public int Position
	{
		 get { } //Length: 8
	}

	public ArenaEnemyLeaderController(IDataModelArenaPlayer enemyProfile, NetworkGuildInfo guildInfo, int position, bool isPlayer) { }

	protected virtual void Finalize() { }

	public IDataModelArenaPlayer get_EnemyProfile() { }

	public NetworkGuildInfo get_GuildInfo() { }

	public bool get_IsPlayer() { }

	public int get_Position() { }

}

