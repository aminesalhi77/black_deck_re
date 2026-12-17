namespace BlackDeck;

public class NetworkResultGuildBossUsersDamage : NetworkBackendResult
{
	[Nullable(1)]
	public List<UserDamageInfo> Users; //Field offset: 0x48

	public NetworkResultGuildBossUsersDamage() { }

}

