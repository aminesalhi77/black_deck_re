namespace BlackDeck.UI;

public class GuildBossTopDamageWindowData : WindowData
{
	[Nullable(1)]
	public IReadOnlyList<UserDamageInfo> Users; //Field offset: 0x10

	public GuildBossTopDamageWindowData() { }

}

