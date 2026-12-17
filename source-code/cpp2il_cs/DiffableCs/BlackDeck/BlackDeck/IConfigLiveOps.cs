namespace BlackDeck;

[NullableContext(1)]
public interface IConfigLiveOps
{

	public int CalculatingMinutes
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IConfigLiveOpsGroup> Groups
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IConfigLiveOpsEvent> LiveOps
	{
		 get { } //Length: 0
	}

	public string RegularGroupId
	{
		 get { } //Length: 0
	}

	public int get_CalculatingMinutes() { }

	public IReadOnlyList<IConfigLiveOpsGroup> get_Groups() { }

	public IReadOnlyList<IConfigLiveOpsEvent> get_LiveOps() { }

	public string get_RegularGroupId() { }

	public IConfigLiveOpsEvent GetLiveOps(string eventId) { }

	public IConfigLiveOpsGroup GetLiveOpsGroup(string eventId) { }

	public IEnumerable<String> GetLiveOpsIdsByGroup(string groupId) { }

	[NullableContext(2)]
	public IReadOnlyList<String> GetLiveOpsIdsByGroupId(string groupId) { }

	public IConfigMission GetMission(string missionId) { }

	[NullableContext(2)]
	public IConfigMission GetMission(int index) { }

	public void Initialize(IDataPlayer playerData) { }

	public bool IsValidLiveOpsVersion(string subId, int version) { }

	public void OverrideEventsDateTime(IEnumerable<String> eventIds, SerializableDateTimeUtc dateTime, int duration) { }

}

