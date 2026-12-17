namespace BlackDeck;

[NullableContext(1)]
public interface IEventTowerCheckPoint
{

	public int CagedUnitLevel
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataLootConfig> CheckPointReward
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataLootConfig> ChestFinalReward
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataLootConfig> ChestReward
	{
		 get { } //Length: 0
	}

	public int FromFloor
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataLootConfig> GoldReward
	{
		 get { } //Length: 0
	}

	public int MonolithBuff
	{
		 get { } //Length: 0
	}

	public int MonolithFire
	{
		 get { } //Length: 0
	}

	public int MonolithHealFinal
	{
		 get { } //Length: 0
	}

	public int MonolithHealProgress
	{
		 get { } //Length: 0
	}

	public int MonolithPoison
	{
		 get { } //Length: 0
	}

	public int ToFloor
	{
		 get { } //Length: 0
	}

	public int get_CagedUnitLevel() { }

	public IReadOnlyList<IDataLootConfig> get_CheckPointReward() { }

	public IReadOnlyList<IDataLootConfig> get_ChestFinalReward() { }

	public IReadOnlyList<IDataLootConfig> get_ChestReward() { }

	public int get_FromFloor() { }

	public IReadOnlyList<IDataLootConfig> get_GoldReward() { }

	public int get_MonolithBuff() { }

	public int get_MonolithFire() { }

	public int get_MonolithHealFinal() { }

	public int get_MonolithHealProgress() { }

	public int get_MonolithPoison() { }

	public int get_ToFloor() { }

}

