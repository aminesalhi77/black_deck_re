namespace BlackDeck.UI;

public class GuildWarRemoveChampionPopUpData : GuildWarPositionPopUpDataBase
{
	[Nullable(1)]
	public NetworkGuildWarChampion Champion; //Field offset: 0x20

	public GuildWarRemoveChampionPopUpData() { }

}

