namespace Grpc.Net.Client;

[Nullable(0)]
[NullableContext(2)]
public sealed class GrpcChannelOptions
{
	[CompilerGenerated]
	private ChannelCredentials <Credentials>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Nullable<Int32> <MaxSendMessageSize>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private Nullable<Int32> <MaxReceiveMessageSize>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private Nullable<Int32> <MaxRetryAttempts>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private Nullable<Int64> <MaxRetryBufferSize>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private Nullable<Int64> <MaxRetryBufferPerCallSize>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private IList<ICompressionProvider> <CompressionProviders>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private ILoggerFactory <LoggerFactory>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private HttpClient <HttpClient>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private HttpMessageHandler <HttpHandler>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private bool <DisposeHttpClient>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private bool <ThrowOperationCanceledOnCancellation>k__BackingField; //Field offset: 0x71
	[CompilerGenerated]
	private bool <UnsafeUseInsecureChannelCallCredentials>k__BackingField; //Field offset: 0x72
	[CompilerGenerated]
	private ServiceConfig <ServiceConfig>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private IServiceProvider <ServiceProvider>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private Version <HttpVersion>k__BackingField; //Field offset: 0x88

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public IList<ICompressionProvider> CompressionProviders
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ChannelCredentials Credentials
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool DisposeHttpClient
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public HttpClient HttpClient
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public HttpMessageHandler HttpHandler
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Version HttpVersion
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ILoggerFactory LoggerFactory
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Nullable<Int32> MaxReceiveMessageSize
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<Int32> MaxRetryAttempts
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<Int64> MaxRetryBufferPerCallSize
	{
		[CompilerGenerated]
		 get { } //Length: 12
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<Int64> MaxRetryBufferSize
	{
		[CompilerGenerated]
		 get { } //Length: 12
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<Int32> MaxSendMessageSize
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public ServiceConfig ServiceConfig
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public IServiceProvider ServiceProvider
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool ThrowOperationCanceledOnCancellation
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool UnsafeUseInsecureChannelCallCredentials
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public GrpcChannelOptions() { }

	[CompilerGenerated]
	public IList<ICompressionProvider> get_CompressionProviders() { }

	[CompilerGenerated]
	public ChannelCredentials get_Credentials() { }

	[CompilerGenerated]
	public bool get_DisposeHttpClient() { }

	[CompilerGenerated]
	public HttpClient get_HttpClient() { }

	[CompilerGenerated]
	public HttpMessageHandler get_HttpHandler() { }

	[CompilerGenerated]
	public Version get_HttpVersion() { }

	[CompilerGenerated]
	public ILoggerFactory get_LoggerFactory() { }

	[CompilerGenerated]
	public Nullable<Int32> get_MaxReceiveMessageSize() { }

	[CompilerGenerated]
	public Nullable<Int32> get_MaxRetryAttempts() { }

	[CompilerGenerated]
	public Nullable<Int64> get_MaxRetryBufferPerCallSize() { }

	[CompilerGenerated]
	public Nullable<Int64> get_MaxRetryBufferSize() { }

	[CompilerGenerated]
	public Nullable<Int32> get_MaxSendMessageSize() { }

	[CompilerGenerated]
	public ServiceConfig get_ServiceConfig() { }

	[CompilerGenerated]
	public IServiceProvider get_ServiceProvider() { }

	[CompilerGenerated]
	public bool get_ThrowOperationCanceledOnCancellation() { }

	[CompilerGenerated]
	public bool get_UnsafeUseInsecureChannelCallCredentials() { }

	[NullableContext(1)]
	internal T ResolveService(T defaultValue) { }

	[CompilerGenerated]
	public void set_HttpClient(HttpClient value) { }

	[CompilerGenerated]
	public void set_MaxReceiveMessageSize(Nullable<Int32> value) { }

	[CompilerGenerated]
	public void set_MaxRetryAttempts(Nullable<Int32> value) { }

	[CompilerGenerated]
	public void set_MaxRetryBufferPerCallSize(Nullable<Int64> value) { }

	[CompilerGenerated]
	public void set_MaxRetryBufferSize(Nullable<Int64> value) { }

	[CompilerGenerated]
	public void set_MaxSendMessageSize(Nullable<Int32> value) { }

	[CompilerGenerated]
	public void set_ServiceConfig(ServiceConfig value) { }

}

