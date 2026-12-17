namespace BlackDeck.UI;

public class GuildBossCantEnterWindowData : WindowData
{
	[Nullable(1)]
	public IConfigGuildBoss BossConfig; //Field offset: 0x10
	public bool IsHasEnergy; //Field offset: 0x18

	public GuildBossCantEnterWindowData() { }

}

