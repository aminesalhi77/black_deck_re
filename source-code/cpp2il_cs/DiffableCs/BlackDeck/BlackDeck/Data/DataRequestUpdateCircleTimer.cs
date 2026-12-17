namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
public class DataRequestUpdateCircleTimer : BaseRequest<DataRequestUpdateCircleTimer, DataResultUpdateCircleTimer>
{
	[CompilerGenerated]
	private readonly TimersType <TimersType>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly DateTime <ServerTime>k__BackingField; //Field offset: 0x50

	public DateTime ServerTime
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public TimersType TimersType
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DataRequestUpdateCircleTimer(TimersType timersType, DateTime serverTime) { }

	[CompilerGenerated]
	public DateTime get_ServerTime() { }

	[CompilerGenerated]
	public TimersType get_TimersType() { }

}

