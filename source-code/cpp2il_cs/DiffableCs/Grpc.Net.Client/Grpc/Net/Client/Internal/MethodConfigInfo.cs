namespace Grpc.Net.Client.Internal;

[Nullable(0)]
[NullableContext(2)]
internal sealed class MethodConfigInfo
{
	[CompilerGenerated]
	private RetryPolicyInfo <RetryPolicy>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private HedgingPolicyInfo <HedgingPolicy>k__BackingField; //Field offset: 0x18

	public HedgingPolicyInfo HedgingPolicy
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public RetryPolicyInfo RetryPolicy
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public MethodConfigInfo() { }

	[CompilerGenerated]
	public HedgingPolicyInfo get_HedgingPolicy() { }

	[CompilerGenerated]
	public RetryPolicyInfo get_RetryPolicy() { }

	[CompilerGenerated]
	public void set_HedgingPolicy(HedgingPolicyInfo value) { }

	[CompilerGenerated]
	public void set_RetryPolicy(RetryPolicyInfo value) { }

}

