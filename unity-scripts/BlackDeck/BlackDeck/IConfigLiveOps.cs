using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigLiveOps
{
	string RegularGroupId { get; }

	IReadOnlyList<IConfigLiveOpsEvent> LiveOps { get; }

	IReadOnlyList<IConfigLiveOpsGroup> Groups { get; }

	int CalculatingMinutes { get; }

	void Initialize(IDataPlayer playerData);

	IConfigLiveOpsEvent GetLiveOps(string eventId);

	IConfigMission GetMission(string missionId);

	IConfigMission? GetMission(int index);

	IConfigLiveOpsGroup GetLiveOpsGroup(string eventId);

	IReadOnlyList<string?>? GetLiveOpsIdsByGroupId(string? groupId);

	bool IsValidLiveOpsVersion(string subId, int version);

	void OverrideEventsDateTime(IEnumerable<string> eventIds, SerializableDateTimeUtc dateTime, int duration);

	IEnumerable<string> GetLiveOpsIdsByGroup(string groupId);
}
