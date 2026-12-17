namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildIconName : GuildIcon
{
	private const string NoGuildLocalizeKey = "PopUps.Rank.NoClan"; //Field offset: 0x0
	private const string DeletedGuildLocalizeKey = "Info.Guilds.GuildWar.DeletedGuild"; //Field offset: 0x0
	[SerializeField]
	private TMP_Text nameText; //Field offset: 0x68
	[SerializeField]
	private int nameTextMaxSymbols; //Field offset: 0x70

	public GuildIconName() { }

	public virtual void Setup(NetworkGuildInfo guildInfo, bool isHideLevel = false, bool isHideLeague = true) { }

	public void SetupDeletedGuild(NetworkGuildInfo guildInfo, bool isHideLevel = false, bool isShowDeleted = false) { }

}

