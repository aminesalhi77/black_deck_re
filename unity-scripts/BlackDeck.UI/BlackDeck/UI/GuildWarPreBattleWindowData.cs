namespace BlackDeck.UI;

public class GuildWarPreBattleWindowData : WindowData
{
	public NetworkGuildWarChampion ChampionAttacker;

	public NetworkGuildWarChampion ChampionDefender;

	public int DefenderPositionRaw;

	public ConfigEnums.GuildWarPosition DefenderPosition;

	public int DeckIndex;
}
