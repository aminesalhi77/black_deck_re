namespace BlackDeck;

[NullableContext(1)]
public interface IConfigDailyEvents
{

	public IReadOnlyList<IUnitsBucket> TowerBuckets
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IEventTowerCheckPoint> TowerCheckPoints
	{
		 get { } //Length: 0
	}

	public int TowerFirstConst
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IEventTowerFloor> TowerFloors
	{
		 get { } //Length: 0
	}

	public IEventTowerFloor TowerLastFloorEndless
	{
		 get { } //Length: 0
	}

	public int TowerSecondConst
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IUnitsBucket> get_TowerBuckets() { }

	public IReadOnlyList<IEventTowerCheckPoint> get_TowerCheckPoints() { }

	public int get_TowerFirstConst() { }

	public IReadOnlyList<IEventTowerFloor> get_TowerFloors() { }

	public IEventTowerFloor get_TowerLastFloorEndless() { }

	public int get_TowerSecondConst() { }

}

