using System;

namespace BlackDeck;

[Serializable]
public class NetworkParametersGuildBossAddDamage : NetworkParametersBase
{
	public int BossType;

	public int Difficulty;

	public int MaxDifficulty;

	public long Damage;

	public int MaxHp;

	public int Revision;
}
