namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
public class DataRequestGuildSaveRoleInPlayer : BaseRequest<DataRequestGuildSaveRoleInPlayer, DataResultGuildSaveRoleInPlayer>
{
	public GuildRole Role; //Field offset: 0x48

	[JsonConstructor]
	public DataRequestGuildSaveRoleInPlayer() { }

	public DataRequestGuildSaveRoleInPlayer(GuildRole role) { }

}

