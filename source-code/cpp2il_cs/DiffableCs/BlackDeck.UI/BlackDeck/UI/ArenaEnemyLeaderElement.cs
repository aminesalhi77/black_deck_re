namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public sealed class ArenaEnemyLeaderElement : ArenaEnemyElement
{
	[SerializeField]
	private ArenaPlayerInfo playerInfo; //Field offset: 0x80
	[SerializeField]
	private GameObject normalState; //Field offset: 0x88
	[SerializeField]
	private GameObject highlightState; //Field offset: 0x90
	private bool _isPlayer; //Field offset: 0x98
	private int _position; //Field offset: 0x9C

	public ArenaEnemyLeaderElement() { }

	public void OnClick() { }

	public virtual void OnCreate() { }

	public virtual void ResetElement() { }

	public void Setup(IDataModelArenaPlayer enemyProfile, int position, bool isPlayer, NetworkGuildInfo guildInfo) { }

	public virtual void Setup(IDataModelArenaPlayer enemyProfile, NetworkGuildInfo guildInfo, bool isPlayerInfoUpdated = true) { }

}

