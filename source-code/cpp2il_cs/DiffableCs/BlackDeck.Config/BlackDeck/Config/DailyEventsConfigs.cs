namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "EventsConfig", menuName = "ScriptableObject/EventsConfig")]
[Nullable(0)]
[NullableContext(1)]
internal class DailyEventsConfigs : BaseConfig, IConfigDailyEvents, IAutoConfigurable
{
	[Header("Tower")]
	[SerializeField]
	private int towerFirstConst; //Field offset: 0x18
	[SerializeField]
	private int towerSecondConst; //Field offset: 0x1C
	[SerializeField]
	[Space]
	private List<UnitsBucket> towerBuckets; //Field offset: 0x20
	[SerializeField]
	private List<EventTowerFloor> towerFloors; //Field offset: 0x28
	[SerializeField]
	private List<EventTowerCheckPoint> towerCheckPoints; //Field offset: 0x30
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private List<EventTowerFloor> _towerFloors; //Field offset: 0x38

	public override IReadOnlyList<IUnitsBucket> TowerBuckets
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<IEventTowerCheckPoint> TowerCheckPoints
	{
		 get { } //Length: 8
	}

	public override int TowerFirstConst
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<IEventTowerFloor> TowerFloors
	{
		 get { } //Length: 164
	}

	public override IEventTowerFloor TowerLastFloorEndless
	{
		 get { } //Length: 72
	}

	public override int TowerSecondConst
	{
		 get { } //Length: 8
	}

	public DailyEventsConfigs() { }

	public override IReadOnlyList<IUnitsBucket> get_TowerBuckets() { }

	public override IReadOnlyList<IEventTowerCheckPoint> get_TowerCheckPoints() { }

	public override int get_TowerFirstConst() { }

	public override IReadOnlyList<IEventTowerFloor> get_TowerFloors() { }

	public override IEventTowerFloor get_TowerLastFloorEndless() { }

	public override int get_TowerSecondConst() { }

	public override void UpdateConfig(bool strict) { }

}

