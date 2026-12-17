namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
public class DataRequestUpdateOffers : BaseRequest<DataRequestUpdateOffers, DataResultUpdateOffers>
{
	[CompilerGenerated]
	private readonly bool <IsDayTimerUpdate>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly bool <IsDayCircleUpdate>k__BackingField; //Field offset: 0x49
	[CompilerGenerated]
	private readonly DateTime <TimeUtc>k__BackingField; //Field offset: 0x50

	public bool IsDayCircleUpdate
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool IsDayTimerUpdate
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DateTime TimeUtc
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DataRequestUpdateOffers(bool isDayTimerUpdate, bool isDayCircleUpdate, DateTime timeUtc) { }

	[CompilerGenerated]
	public bool get_IsDayCircleUpdate() { }

	[CompilerGenerated]
	public bool get_IsDayTimerUpdate() { }

	[CompilerGenerated]
	public DateTime get_TimeUtc() { }

}

