namespace Grpc.Net.Client.Internal;

[Nullable(0)]
[NullableContext(1)]
internal sealed class RetryPolicyInfo
{
	[CompilerGenerated]
	private readonly int <MaxAttempts>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly TimeSpan <InitialBackoff>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly TimeSpan <MaxBackoff>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly double <BackoffMultiplier>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly List<StatusCode> <RetryableStatusCodes>k__BackingField; //Field offset: 0x30

	public double BackoffMultiplier
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public TimeSpan InitialBackoff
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

	public TimeSpan MaxBackoff
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public List<StatusCode> RetryableStatusCodes
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public RetryPolicyInfo() { }

	[CompilerGenerated]
	public double get_BackoffMultiplier() { }

	[CompilerGenerated]
	public TimeSpan get_InitialBackoff() { }

	[CompilerGenerated]
	public int get_MaxAttempts() { }

	[CompilerGenerated]
	public TimeSpan get_MaxBackoff() { }

	[CompilerGenerated]
	public List<StatusCode> get_RetryableStatusCodes() { }

	[CompilerGenerated]
	public void set_BackoffMultiplier(double value) { }

	[CompilerGenerated]
	public void set_InitialBackoff(TimeSpan value) { }

	[CompilerGenerated]
	public void set_MaxAttempts(int value) { }

	[CompilerGenerated]
	public void set_MaxBackoff(TimeSpan value) { }

	[CompilerGenerated]
	public void set_RetryableStatusCodes(List<StatusCode> value) { }

}

