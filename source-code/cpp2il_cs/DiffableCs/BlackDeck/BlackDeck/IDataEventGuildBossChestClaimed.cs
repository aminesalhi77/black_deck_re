namespace BlackDeck;

[NullableContext(1)]
public interface IDataEventGuildBossChestClaimed : IDataEventBase, IEventBase
{

	public GuildBossDifficulty BossDifficulty
	{
		 get { } //Length: 0
	}

	public string BossName
	{
		 get { } //Length: 0
	}

	public string ChestId
	{
		 get { } //Length: 0
	}

	public bool IsExtraChest
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataModelItem> Rewards
	{
		 get { } //Length: 0
	}

	public GuildBossDifficulty get_BossDifficulty() { }

	public string get_BossName() { }

	public string get_ChestId() { }

	public bool get_IsExtraChest() { }

	public IReadOnlyList<IDataModelItem> get_Rewards() { }

}

