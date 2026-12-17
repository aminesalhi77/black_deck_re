namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class DataRequestUpdateResourceTimer : BaseRequest<DataRequestUpdateResourceTimer, DataResultUpdateResourceTimer>
{
	[CompilerGenerated]
	private readonly ICollection<UpdateResourceTimerRequestData> <UpdateData>k__BackingField; //Field offset: 0x48

	public ICollection<UpdateResourceTimerRequestData> UpdateData
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DataRequestUpdateResourceTimer(ICollection<UpdateResourceTimerRequestData> updateData) { }

	[CompilerGenerated]
	public ICollection<UpdateResourceTimerRequestData> get_UpdateData() { }

}

