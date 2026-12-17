namespace BlackDeck.UI;

public class GuildBossLabelWindow : BossWindow
{
	[Nullable(1)]
	[SerializeField]
	private TMP_Text guildBossName; //Field offset: 0x158

	public GuildBossLabelWindow() { }

	protected virtual void OnOpen() { }

}

