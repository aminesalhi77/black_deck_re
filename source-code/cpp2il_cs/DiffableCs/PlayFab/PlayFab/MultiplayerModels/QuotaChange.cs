namespace PlayFab.MultiplayerModels;

[Nullable(0)]
[NullableContext(1)]
public class QuotaChange : PlayFabBaseModel
{
	public string ChangeDescription; //Field offset: 0x10
	public List<CoreCapacityChange> Changes; //Field offset: 0x18
	public bool IsPendingReview; //Field offset: 0x20
	public string Notes; //Field offset: 0x28
	public string RequestId; //Field offset: 0x30
	public string ReviewComments; //Field offset: 0x38
	public bool WasApproved; //Field offset: 0x40

	public QuotaChange() { }

}

