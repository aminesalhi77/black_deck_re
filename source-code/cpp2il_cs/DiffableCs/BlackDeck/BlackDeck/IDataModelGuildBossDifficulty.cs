namespace BlackDeck;

[NullableContext(1)]
public interface IDataModelGuildBossDifficulty
{

	public IReadOnlyList<IDataModelGuildBossChest> Chests
	{
		 get { } //Length: 0
	}

	public long Damage
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataModelGuildBossChest> get_Chests() { }

	public long get_Damage() { }

}

