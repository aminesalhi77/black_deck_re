using System;

namespace BlackDeck;

[Serializable]
public class NetworkParametersGuildBossUsersDamage : NetworkParametersBase
{
	public int BossType;

	public int Difficulty;

	public int Revision;
}
