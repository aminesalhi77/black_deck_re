namespace BlackDeck;

[NullableContext(1)]
public interface IDataModelMission
{

	public IConfigMission Config
	{
		 get { } //Length: 0
	}

	public string Id
	{
		 get { } //Length: 0
	}

	public bool IsAvailable
	{
		 get { } //Length: 0
	}

	public bool IsCollected
	{
		 get { } //Length: 0
	}

	public bool IsComplete
	{
		 get { } //Length: 0
	}

	public bool IsLocked
	{
		 get { } //Length: 0
	}

	[Nullable(2)]
	public IDataModelMission PrevMission
	{
		[NullableContext(2)]
		 get { } //Length: 0
	}

	public int TargetValue
	{
		 get { } //Length: 0
	}

	public int Tier
	{
		 get { } //Length: 0
	}

	public MissionTrigger Trigger
	{
		 get { } //Length: 0
	}

	public MissionType Type
	{
		 get { } //Length: 0
	}

	public int ValueCurrent
	{
		 get { } //Length: 0
	}

	public void CheckIsAvailable(IDataRootModelMissions missions) { }

	public void ClearRewardCache() { }

	public IConfigMission get_Config() { }

	public string get_Id() { }

	public bool get_IsAvailable() { }

	public bool get_IsCollected() { }

	public bool get_IsComplete() { }

	public bool get_IsLocked() { }

	[NullableContext(2)]
	public IDataModelMission get_PrevMission() { }

	public int get_TargetValue() { }

	public int get_Tier() { }

	public MissionTrigger get_Trigger() { }

	public MissionType get_Type() { }

	public int get_ValueCurrent() { }

	public IReadOnlyList<IDataModelItem> GetReward(IGameRandom random = null) { }

}

