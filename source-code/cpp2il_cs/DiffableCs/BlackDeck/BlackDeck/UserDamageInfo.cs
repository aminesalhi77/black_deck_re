namespace BlackDeck;

public class UserDamageInfo
{
	[Nullable(1)]
	public string UserId; //Field offset: 0x10
	public long CausedDamage; //Field offset: 0x18
	public int AttackCount; //Field offset: 0x20

	public UserDamageInfo() { }

}

