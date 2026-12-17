namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class DataMoneyBox : IDataMoneyBox
{
	[SerializeField]
	internal string id; //Field offset: 0x10
	[SerializeField]
	internal int startValue; //Field offset: 0x18
	[SerializeField]
	internal int capacity; //Field offset: 0x1C
	[SerializeField]
	internal float campaignReward; //Field offset: 0x20
	[SerializeField]
	internal float towerReward; //Field offset: 0x24
	[SerializeField]
	internal float dungeonReward; //Field offset: 0x28
	[SerializeField]
	internal float arenaReward; //Field offset: 0x2C

	public override float ArenaReward
	{
		 get { } //Length: 8
	}

	public override float CampaignReward
	{
		 get { } //Length: 8
	}

	public override int Capacity
	{
		 get { } //Length: 8
	}

	public override float DungeonReward
	{
		 get { } //Length: 8
	}

	public override string Id
	{
		 get { } //Length: 8
	}

	public override int StartValue
	{
		 get { } //Length: 8
	}

	public override float TowerReward
	{
		 get { } //Length: 8
	}

	public DataMoneyBox() { }

	public override float get_ArenaReward() { }

	public override float get_CampaignReward() { }

	public override int get_Capacity() { }

	public override float get_DungeonReward() { }

	public override string get_Id() { }

	public override int get_StartValue() { }

	public override float get_TowerReward() { }

}

