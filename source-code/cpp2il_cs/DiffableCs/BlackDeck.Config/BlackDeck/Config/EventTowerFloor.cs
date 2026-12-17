namespace BlackDeck.Config;

public class EventTowerFloor : IEventTowerFloor, ISerializationCallbackReceiver
{
	[SerializeField]
	private int minBucket; //Field offset: 0x10
	[SerializeField]
	private int maxBucket; //Field offset: 0x14
	[SerializeField]
	[Space]
	private int unitLevel; //Field offset: 0x18
	private ObscuredInt _obscuredMinBucket; //Field offset: 0x1C
	private ObscuredInt _obscuredMaxBucket; //Field offset: 0x30
	private ObscuredInt _obscuredUnitLevel; //Field offset: 0x44

	public override int MaxBucket
	{
		 get { } //Length: 48
	}

	public override int MinBucket
	{
		 get { } //Length: 48
	}

	public override int UnitLevel
	{
		 get { } //Length: 48
	}

	public EventTowerFloor(int minBucket, int maxBucket, int unitLevel) { }

	public override int get_MaxBucket() { }

	public override int get_MinBucket() { }

	public override int get_UnitLevel() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

}

