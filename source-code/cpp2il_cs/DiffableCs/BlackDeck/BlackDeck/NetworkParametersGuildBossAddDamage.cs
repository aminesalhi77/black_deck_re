namespace BlackDeck;

public class NetworkParametersGuildBossAddDamage : NetworkParametersBase
{
	public int BossType; //Field offset: 0x88
	public int Difficulty; //Field offset: 0x8C
	public int MaxDifficulty; //Field offset: 0x90
	public long Damage; //Field offset: 0x98
	public int MaxHp; //Field offset: 0xA0
	public int Revision; //Field offset: 0xA4

	public NetworkParametersGuildBossAddDamage() { }

}

