namespace Grpc.Net.Client.Internal;

[Nullable(0)]
[NullableContext(1)]
internal sealed class GrpcMethodInfo
{
	[CompilerGenerated]
	private readonly GrpcCallScope <LogScope>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Uri <CallUri>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[Nullable(2)]
	private readonly MethodConfigInfo <MethodConfig>k__BackingField; //Field offset: 0x20

	public Uri CallUri
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public GrpcCallScope LogScope
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[Nullable(2)]
	public MethodConfigInfo MethodConfig
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
	}

	public GrpcMethodInfo(GrpcCallScope logScope, Uri callUri, MethodConfig methodConfig) { }

	internal static HedgingPolicyInfo CreateHedgingPolicy(HedgingPolicy h) { }

	[NullableContext(2)]
	private MethodConfigInfo CreateMethodConfig(MethodConfig methodConfig) { }

	internal static RetryPolicyInfo CreateRetryPolicy(RetryPolicy r) { }

	[CompilerGenerated]
	public Uri get_CallUri() { }

	[CompilerGenerated]
	public GrpcCallScope get_LogScope() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public MethodConfigInfo get_MethodConfig() { }

}

