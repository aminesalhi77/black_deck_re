namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
internal sealed class ArenaEnemyPreBattleElement : ArenaEnemyElement
{
	[SerializeField]
	private ArenaPlayerInfo playerInfo; //Field offset: 0x80
	private IFeatureArena _featureArena; //Field offset: 0x88

	public ArenaEnemyPreBattleElement() { }

	public virtual void OnCreate() { }

	public void OnTap() { }

	public virtual void ResetElement() { }

	public virtual void Setup(IDataModelArenaPlayer player, NetworkGuildInfo guildInfo, bool isPlayerInfoUpdated = true) { }

}

