namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public abstract class ArenaEnemyElement : ScaleElement
{
	protected IFeatureArena FeatureArena; //Field offset: 0x68
	protected readonly ArenaPlayerInfoUpdater EnemyProfileUpdater; //Field offset: 0x70
	protected readonly GuildInfoUpdater GuildInfoUpdater; //Field offset: 0x78

	protected ArenaEnemyElement() { }

	public virtual void OnCreate() { }

	private void OnPlayerChanged() { }

	public virtual void ResetElement() { }

	public override void Setup(IDataModelArenaPlayer enemyProfile, NetworkGuildInfo guildInfo, bool isPlayerInfoUpdated = true) { }

}

