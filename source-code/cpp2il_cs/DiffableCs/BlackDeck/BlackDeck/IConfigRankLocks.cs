namespace BlackDeck;

[NullableContext(1)]
public interface IConfigRankLocks
{

	public bool IsDeepLinkingEnabled
	{
		 get { } //Length: 0
	}

	public IRankLock[] Locks
	{
		 get { } //Length: 0
	}

	public DateTime NewbieUnlockDate
	{
		 get { } //Length: 0
	}

	public IRankLock Get(LockFeature feature) { }

	public bool get_IsDeepLinkingEnabled() { }

	public IRankLock[] get_Locks() { }

	public DateTime get_NewbieUnlockDate() { }

}

