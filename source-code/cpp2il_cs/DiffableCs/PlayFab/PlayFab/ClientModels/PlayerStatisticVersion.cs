namespace PlayFab.ClientModels;

public class PlayerStatisticVersion : PlayFabBaseModel
{
	public DateTime ActivationTime; //Field offset: 0x10
	public Nullable<DateTime> DeactivationTime; //Field offset: 0x18
	public Nullable<DateTime> ScheduledActivationTime; //Field offset: 0x28
	public Nullable<DateTime> ScheduledDeactivationTime; //Field offset: 0x38
	[Nullable(1)]
	public string StatisticName; //Field offset: 0x48
	public uint Version; //Field offset: 0x50

	public PlayerStatisticVersion() { }

}

