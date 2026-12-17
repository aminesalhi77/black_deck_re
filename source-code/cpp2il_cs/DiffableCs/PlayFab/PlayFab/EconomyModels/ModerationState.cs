namespace PlayFab.EconomyModels;

public class ModerationState : PlayFabBaseModel
{
	public Nullable<DateTime> LastModifiedDate; //Field offset: 0x10
	[Nullable(1)]
	public string Reason; //Field offset: 0x20
	public Nullable<ModerationStatus> Status; //Field offset: 0x28

	public ModerationState() { }

}

