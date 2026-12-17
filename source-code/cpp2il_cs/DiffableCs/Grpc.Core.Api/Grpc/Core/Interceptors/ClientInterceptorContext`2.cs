namespace Grpc.Core.Interceptors;

[Nullable(0)]
[NullableContext(1)]
public struct ClientInterceptorContext
{
	[CompilerGenerated]
	private readonly Method<TRequest, TResponse> <Method>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[Nullable(2)]
	private readonly string <Host>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly CallOptions <Options>k__BackingField; //Field offset: 0x0

	[Nullable(2)]
	public string Host
	{
		[CompilerGenerated]
		[IsReadOnly]
		[NullableContext(2)]
		 get { } //Length: 8
	}

	public Method<TRequest, TResponse> Method
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
	}

	public CallOptions Options
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 20
	}

	public ClientInterceptorContext`2(Method<TRequest, TResponse> method, string host, CallOptions options) { }

	[CompilerGenerated]
	[IsReadOnly]
	[NullableContext(2)]
	public string get_Host() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Method<TRequest, TResponse> get_Method() { }

	[CompilerGenerated]
	[IsReadOnly]
	public CallOptions get_Options() { }

}

