namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildWarPreBattleWindowData : WindowData
{
	public NetworkGuildWarChampion ChampionAttacker; //Field offset: 0x10
	public NetworkGuildWarChampion ChampionDefender; //Field offset: 0x18
	public int DefenderPositionRaw; //Field offset: 0x20
	public GuildWarPosition DefenderPosition; //Field offset: 0x24
	public int DeckIndex; //Field offset: 0x28

	public GuildWarPreBattleWindowData() { }

}

