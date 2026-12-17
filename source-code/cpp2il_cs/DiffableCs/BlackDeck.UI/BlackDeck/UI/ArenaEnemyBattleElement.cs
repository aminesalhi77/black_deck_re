namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
internal sealed class ArenaEnemyBattleElement : ArenaEnemyElement
{
	[SerializeField]
	private ArenaPlayerInfo playerInfo; //Field offset: 0x80
	[SerializeField]
	private GameObject backgroundNormal; //Field offset: 0x88
	[SerializeField]
	private GameObject backgroundWin; //Field offset: 0x90
	private bool _isWin; //Field offset: 0x98
	[CompilerGenerated]
	private int <UIPosition>k__BackingField; //Field offset: 0x9C

	public BigNumber DeckPower
	{
		 get { } //Length: 28
	}

	public IDataModelArenaPlayer Player
	{
		 get { } //Length: 28
	}

	public int UIPosition
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public ArenaEnemyBattleElement() { }

	public BigNumber get_DeckPower() { }

	public IDataModelArenaPlayer get_Player() { }

	[CompilerGenerated]
	public int get_UIPosition() { }

	public void OnClick() { }

	public virtual void OnCreate() { }

	public virtual void ResetElement() { }

	[CompilerGenerated]
	public void set_UIPosition(int value) { }

	public void Setup(IDataModelArenaPlayer player, bool isWin, NetworkGuildInfo guildInfo) { }

	public virtual void Setup(IDataModelArenaPlayer player, NetworkGuildInfo guildInfo, bool isPlayerInfoUpdated = true) { }

}

