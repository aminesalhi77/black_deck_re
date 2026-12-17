namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class EventTowerCheckPoint : IEventTowerCheckPoint
{
	[SerializeField]
	private int fromFloor; //Field offset: 0x10
	[SerializeField]
	private int toFloor; //Field offset: 0x14
	[SerializeField]
	[Space]
	private int cagedUnitLevel; //Field offset: 0x18
	[SerializeField]
	[Space]
	private int monolithHealProgress; //Field offset: 0x1C
	[SerializeField]
	private int monolithHealFinal; //Field offset: 0x20
	[SerializeField]
	private int monolithBuff; //Field offset: 0x24
	[SerializeField]
	private int monolithFire; //Field offset: 0x28
	[SerializeField]
	private int monolithPoison; //Field offset: 0x2C
	[SerializeField]
	[Space]
	private List<DataLootConfig> goldReward; //Field offset: 0x30
	[SerializeField]
	private List<DataLootConfig> chestReward; //Field offset: 0x38
	[SerializeField]
	private List<DataLootConfig> chestFinalReward; //Field offset: 0x40
	[SerializeField]
	private List<DataLootConfig> checkPointReward; //Field offset: 0x48

	public override int CagedUnitLevel
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<IDataLootConfig> CheckPointReward
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<IDataLootConfig> ChestFinalReward
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<IDataLootConfig> ChestReward
	{
		 get { } //Length: 8
	}

	public override int FromFloor
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<IDataLootConfig> GoldReward
	{
		 get { } //Length: 8
	}

	public override int MonolithBuff
	{
		 get { } //Length: 8
	}

	public override int MonolithFire
	{
		 get { } //Length: 8
	}

	public override int MonolithHealFinal
	{
		 get { } //Length: 8
	}

	public override int MonolithHealProgress
	{
		 get { } //Length: 8
	}

	public override int MonolithPoison
	{
		 get { } //Length: 8
	}

	public override int ToFloor
	{
		 get { } //Length: 8
	}

	public EventTowerCheckPoint(int fromFloor, int toFloor, int cagedUnitLevel, int monolithHealProgress, int monolithHealFinal, int monolithBuff, int monolithFire, int monolithPoison, List<DataLootConfig> goldReward, List<DataLootConfig> chestReward, List<DataLootConfig> chestFinalReward, List<DataLootConfig> checkPointReward) { }

	public override int get_CagedUnitLevel() { }

	public override IReadOnlyList<IDataLootConfig> get_CheckPointReward() { }

	public override IReadOnlyList<IDataLootConfig> get_ChestFinalReward() { }

	public override IReadOnlyList<IDataLootConfig> get_ChestReward() { }

	public override int get_FromFloor() { }

	public override IReadOnlyList<IDataLootConfig> get_GoldReward() { }

	public override int get_MonolithBuff() { }

	public override int get_MonolithFire() { }

	public override int get_MonolithHealFinal() { }

	public override int get_MonolithHealProgress() { }

	public override int get_MonolithPoison() { }

	public override int get_ToFloor() { }

}

