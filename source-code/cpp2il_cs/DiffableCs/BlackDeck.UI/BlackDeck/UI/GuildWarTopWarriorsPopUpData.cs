namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildWarTopWarriorsPopUpData : GuildWarWindowData
{
	public IEnumerable<NetworkGuildWarChampion> ChampionsAttack; //Field offset: 0x18
	public IEnumerable<NetworkGuildWarChampion> ChampionsDefend; //Field offset: 0x20

	public GuildWarTopWarriorsPopUpData() { }

}

