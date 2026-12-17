namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildWarChampionsPopUpData : WindowData
{
	public bool IsPlanningState; //Field offset: 0x10
	public NetworkGuildInfo GuildInfo; //Field offset: 0x18
	public int GuildWarPoints; //Field offset: 0x20
	public string WarId; //Field offset: 0x28
	public string GuildId; //Field offset: 0x30
	public IEnumerable<NetworkGuildWarChampion> Champions; //Field offset: 0x38
	public bool SelectChampionsAction; //Field offset: 0x40

	public GuildWarChampionsPopUpData() { }

}

