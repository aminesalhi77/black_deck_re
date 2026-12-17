namespace PlayFab.MultiplayerModels;

public class ScheduledStandbySettings : PlayFabBaseModel
{
	public bool IsEnabled; //Field offset: 0x10
	[Nullable(1)]
	public List<Schedule> ScheduleList; //Field offset: 0x18

	public ScheduledStandbySettings() { }

}

