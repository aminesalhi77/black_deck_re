namespace BlackDeck;

[NullableContext(1)]
public interface IConfigMission
{

	public int BlockerMissionIndex
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IConfigMissionCondition> Conditions
	{
		 get { } //Length: 0
	}

	public bool Countable
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<String> EventsId
	{
		 get { } //Length: 0
	}

	public string Go
	{
		 get { } //Length: 0
	}

	public string Group
	{
		 get { } //Length: 0
	}

	public string Icon
	{
		 get { } //Length: 0
	}

	public string Id
	{
		 get { } //Length: 0
	}

	public int Index
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataLootConfig> Loot
	{
		 get { } //Length: 0
	}

	public int Rank
	{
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

	public string Title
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

	public int get_BlockerMissionIndex() { }

	public IReadOnlyList<IConfigMissionCondition> get_Conditions() { }

	public bool get_Countable() { }

	public IReadOnlyList<String> get_EventsId() { }

	public string get_Go() { }

	public string get_Group() { }

	public string get_Icon() { }

	public string get_Id() { }

	public int get_Index() { }

	public IReadOnlyList<IDataLootConfig> get_Loot() { }

	public int get_Rank() { }

	public int get_TargetValue() { }

	public int get_Tier() { }

	public string get_Title() { }

	public MissionTrigger get_Trigger() { }

	public MissionType get_Type() { }

	public bool IsMatch(MissionTrigger trigger, DataMissionConditions checkConditions) { }

}

