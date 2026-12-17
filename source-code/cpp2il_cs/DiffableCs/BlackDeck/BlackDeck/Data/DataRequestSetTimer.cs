namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
public class DataRequestSetTimer : BaseRequest<DataRequestSetTimer, DataResultSetTimer>
{
	[CompilerGenerated]
	private readonly TimersType <TimersType>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly DateTime <Value>k__BackingField; //Field offset: 0x50

	public TimersType TimersType
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DateTime Value
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DataRequestSetTimer(TimersType timersType, DateTime value) { }

	[CompilerGenerated]
	public TimersType get_TimersType() { }

	[CompilerGenerated]
	public DateTime get_Value() { }

}

