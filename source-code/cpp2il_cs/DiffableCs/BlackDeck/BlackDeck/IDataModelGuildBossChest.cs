namespace BlackDeck;

[NullableContext(1)]
public interface IDataModelGuildBossChest
{

	public string Chest
	{
		 get { } //Length: 0
	}

	public int Damage
	{
		 get { } //Length: 0
	}

	public GuildBossChestRewardType RewardType
	{
		 get { } //Length: 0
	}

	public string get_Chest() { }

	public int get_Damage() { }

	public GuildBossChestRewardType get_RewardType() { }

}

