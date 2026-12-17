namespace BlackDeck.UI;

public abstract class ArenaEnemyElement : ScaleElement
{
	protected IFeatureArena FeatureArena;

	protected readonly ArenaPlayerInfoUpdater EnemyProfileUpdater;

	protected readonly GuildInfoUpdater GuildInfoUpdater;

	public override void OnCreate()
	{
	}

	public virtual void Setup(IDataModelArenaPlayer enemyProfile, NetworkGuildInfo guildInfo, bool isPlayerInfoUpdated = true)
	{
	}

	public override void ResetElement()
	{
	}

	private void OnPlayerChanged()
	{
	}
}
