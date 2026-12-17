using System;

namespace BlackDeck;

[Serializable]
public class UserDamageInfo
{
	public string UserId;

	public long CausedDamage;

	public int AttackCount;
}
