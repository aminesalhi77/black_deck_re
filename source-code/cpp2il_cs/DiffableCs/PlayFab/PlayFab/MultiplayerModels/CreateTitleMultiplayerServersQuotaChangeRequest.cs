namespace PlayFab.MultiplayerModels;

[Nullable(0)]
[NullableContext(1)]
public class CreateTitleMultiplayerServersQuotaChangeRequest : PlayFabRequestCommon
{
	public string ChangeDescription; //Field offset: 0x18
	public List<CoreCapacityChange> Changes; //Field offset: 0x20
	public string ContactEmail; //Field offset: 0x28
	public Dictionary<String, String> CustomTags; //Field offset: 0x30
	public string Notes; //Field offset: 0x38
	public Nullable<DateTime> StartDate; //Field offset: 0x40

	public CreateTitleMultiplayerServersQuotaChangeRequest() { }

}

