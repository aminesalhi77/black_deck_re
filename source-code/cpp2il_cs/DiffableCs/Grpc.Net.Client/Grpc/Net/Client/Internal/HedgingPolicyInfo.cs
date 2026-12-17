namespace Grpc.Net.Client.Internal;

[Nullable(0)]
[NullableContext(1)]
internal sealed class HedgingPolicyInfo
{
	[CompilerGenerated]
	private int <MaxAttempts>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private TimeSpan <HedgingDelay>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly List<StatusCode> <NonFatalStatusCodes>k__BackingField; //Field offset: 0x20

	public TimeSpan HedgingDelay
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public int MaxAttempts
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public List<StatusCode> NonFatalStatusCodes
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public HedgingPolicyInfo() { }

	[CompilerGenerated]
	public TimeSpan get_HedgingDelay() { }

	[CompilerGenerated]
	public int get_MaxAttempts() { }

	[CompilerGenerated]
	public List<StatusCode> get_NonFatalStatusCodes() { }

	[CompilerGenerated]
	public void set_HedgingDelay(TimeSpan value) { }

	[CompilerGenerated]
	public void set_MaxAttempts(int value) { }

	[CompilerGenerated]
	public void set_NonFatalStatusCodes(List<StatusCode> value) { }

}

