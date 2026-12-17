namespace Grpc.Net.Client.Internal;

[Nullable(0)]
[NullableContext(2)]
internal sealed class DefaultCallCredentialsConfigurator : CallCredentialsConfiguratorBase
{
	[CompilerGenerated]
	private AsyncAuthInterceptor <Interceptor>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private IReadOnlyList<CallCredentials> <CompositeCredentials>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private AuthInterceptorContext <CachedContext>k__BackingField; //Field offset: 0x20

	public AuthInterceptorContext CachedContext
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public private IReadOnlyList<CallCredentials> CompositeCredentials
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private AsyncAuthInterceptor Interceptor
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public DefaultCallCredentialsConfigurator() { }

	[CompilerGenerated]
	public AuthInterceptorContext get_CachedContext() { }

	[CompilerGenerated]
	public IReadOnlyList<CallCredentials> get_CompositeCredentials() { }

	[CompilerGenerated]
	public AsyncAuthInterceptor get_Interceptor() { }

	public void ResetPerCallCredentialState() { }

	[CompilerGenerated]
	public void set_CachedContext(AuthInterceptorContext value) { }

	[CompilerGenerated]
	private void set_CompositeCredentials(IReadOnlyList<CallCredentials> value) { }

	[CompilerGenerated]
	private void set_Interceptor(AsyncAuthInterceptor value) { }

}

