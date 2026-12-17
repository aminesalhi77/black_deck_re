namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
internal sealed class ArenaEnemyLogElement : ArenaEnemyElement
{
	[SerializeField]
	private ArenaPlayerInfo playerInfo; //Field offset: 0x80
	[SerializeField]
	[Space]
	private TMP_Text timeAgoText; //Field offset: 0x88
	private bool _isAttack; //Field offset: 0x90
	private IDataModelArenaLog _attackLog; //Field offset: 0x98
	private IFeatureTimer _featureTimer; //Field offset: 0xA0

	public ArenaEnemyLogElement() { }

	public virtual void OnCreate() { }

	public void OnTap() { }

	public virtual void ResetElement() { }

	public void Setup(IDataModelArenaLog attackLog, bool isAttack) { }

	public virtual void Setup(IDataModelArenaPlayer enemyProfile, NetworkGuildInfo guildInfo, bool isPlayerInfoUpdated = true) { }

}

