namespace BlackDeck;

public class NetworkResultGuildBossAddDamage : NetworkBackendResult
{
	public long UserDamage; //Field offset: 0x48
	public bool IsKilled; //Field offset: 0x50

	public NetworkResultGuildBossAddDamage() { }

}

