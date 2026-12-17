namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildWarBastionWindowData : WindowData
{
	public GuildWarPosition Position; //Field offset: 0x10
	public string WarId; //Field offset: 0x18
	public IReadOnlyList<IGuildWarBastionInfo> BastionInfos; //Field offset: 0x20

	public GuildWarBastionWindowData() { }

}

