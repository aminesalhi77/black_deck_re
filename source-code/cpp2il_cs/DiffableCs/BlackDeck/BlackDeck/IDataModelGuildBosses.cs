namespace BlackDeck;

[NullableContext(1)]
public interface IDataModelGuildBosses
{

	public IReadOnlyDictionary<GuildBossType, IDataModelGuildBoss> Bosses
	{
		 get { } //Length: 0
	}

	public bool IsAlert
	{
		 get { } //Length: 0
	}

	public bool IsUnlockedShow
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<String> UsedCards
	{
		 get { } //Length: 0
	}

	public IReadOnlyDictionary<GuildBossType, IDataModelGuildBoss> get_Bosses() { }

	public bool get_IsAlert() { }

	public bool get_IsUnlockedShow() { }

	public IReadOnlyList<String> get_UsedCards() { }

}

