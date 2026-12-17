namespace Grpc.Net.Client;

[DebuggerDisplay("{DebuggerToString(),nq}")]
[Nullable(0)]
[NullableContext(1)]
public sealed class GrpcChannel : ChannelBase, IDisposable
{
	[IsReadOnly]
	[NullableContext(0)]
	private struct HttpHandlerContext : IEquatable<HttpHandlerContext>
	{
		[CompilerGenerated]
		private readonly HttpHandlerType <HttpHandlerType>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private readonly Nullable<TimeSpan> <ConnectTimeout>k__BackingField; //Field offset: 0x8
		[CompilerGenerated]
		private readonly Nullable<TimeSpan> <ConnectionIdleTimeout>k__BackingField; //Field offset: 0x18

		public Nullable<TimeSpan> ConnectionIdleTimeout
		{
			[CompilerGenerated]
			 get { } //Length: 12
		}

		public Nullable<TimeSpan> ConnectTimeout
		{
			[CompilerGenerated]
			 get { } //Length: 12
		}

		public HttpHandlerType HttpHandlerType
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		public HttpHandlerContext(HttpHandlerType HttpHandlerType, Nullable<TimeSpan> ConnectTimeout = null, Nullable<TimeSpan> ConnectionIdleTimeout = null) { }

		[CompilerGenerated]
		public void Deconstruct(out HttpHandlerType HttpHandlerType, out Nullable<TimeSpan>& ConnectTimeout, out Nullable<TimeSpan>& ConnectionIdleTimeout) { }

		[CompilerGenerated]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		public override bool Equals(HttpHandlerContext other) { }

		[CompilerGenerated]
		public Nullable<TimeSpan> get_ConnectionIdleTimeout() { }

		[CompilerGenerated]
		public Nullable<TimeSpan> get_ConnectTimeout() { }

		[CompilerGenerated]
		public HttpHandlerType get_HttpHandlerType() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[NullableContext(0)]
	private static class Log
	{
		[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
		[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 1, 2})]
		private static readonly Action<ILogger, String, Exception> __AddressPathUnusedCallback; //Field offset: 0x0

		private static Log() { }

		[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
		[LoggerMessage(Level = LogLevel::Debug (1), EventId = 1, EventName = "AddressPathUnused", Message = "The path in the channel's address '{Address}' won't be used when making gRPC calls. A DelegatingHandler can be used to include a path with gRPC calls. See https://aka.ms/aspnet/grpc/subdir for details.")]
		[NullableContext(1)]
		public static void AddressPathUnused(ILogger logger, string address) { }

	}

	[IsReadOnly]
	[Nullable(0)]
	[NullableContext(2)]
	private struct MethodKey : IEquatable<MethodKey>
	{
		[CompilerGenerated]
		private readonly string <Service>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private readonly string <Method>k__BackingField; //Field offset: 0x8

		public string Method
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		public string Service
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		public MethodKey(string service, string method) { }

		public virtual bool Equals(object obj) { }

		public override bool Equals(MethodKey other) { }

		[CompilerGenerated]
		public string get_Method() { }

		[CompilerGenerated]
		public string get_Service() { }

		public virtual int GetHashCode() { }

	}

	private readonly object _lock; //Field offset: 0x18
	private readonly ThreadSafeLookup<IMethod, GrpcMethodInfo> _methodInfoCache; //Field offset: 0x20
	private readonly Func<IMethod, GrpcMethodInfo> _createMethodInfoFunc; //Field offset: 0x28
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private readonly Dictionary<MethodKey, MethodConfig> _serviceConfigMethods; //Field offset: 0x30
	private readonly bool _isSecure; //Field offset: 0x38
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private readonly List<CallCredentials> _callCredentials; //Field offset: 0x40
	private readonly HashSet<IDisposable> _activeCalls; //Field offset: 0x48
	[CompilerGenerated]
	private readonly Uri <Address>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly HttpMessageInvoker <HttpInvoker>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly Nullable<TimeSpan> <ConnectTimeout>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly Nullable<TimeSpan> <ConnectionIdleTimeout>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly HttpHandlerType <HttpHandlerType>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly Nullable<Int32> <SendMaxMessageSize>k__BackingField; //Field offset: 0x84
	[CompilerGenerated]
	private readonly Nullable<Int32> <ReceiveMaxMessageSize>k__BackingField; //Field offset: 0x8C
	[CompilerGenerated]
	private readonly Nullable<Int32> <MaxRetryAttempts>k__BackingField; //Field offset: 0x94
	[CompilerGenerated]
	private readonly Nullable<Int64> <MaxRetryBufferSize>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private readonly Nullable<Int64> <MaxRetryBufferPerCallSize>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private readonly ILoggerFactory <LoggerFactory>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	private readonly ILogger <Logger>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	private readonly bool <ThrowOperationCanceledOnCancellation>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	private readonly bool <UnsafeUseInsecureChannelCallCredentials>k__BackingField; //Field offset: 0xD1
	[CompilerGenerated]
	private readonly Dictionary<String, ICompressionProvider> <CompressionProviders>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	private readonly string <MessageAcceptEncoding>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	private bool <Disposed>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	private readonly Version <HttpVersion>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	[Nullable(2)]
	private readonly ChannelRetryThrottling <RetryThrottling>k__BackingField; //Field offset: 0xF8
	internal long CurrentRetryBufferSize; //Field offset: 0x100
	internal ISystemClock Clock; //Field offset: 0x108
	internal IOperatingSystem OperatingSystem; //Field offset: 0x110
	internal IRandomGenerator RandomGenerator; //Field offset: 0x118
	internal IDebugger Debugger; //Field offset: 0x120
	internal bool DisableClientDeadline; //Field offset: 0x128
	internal long MaxTimerDueTime; //Field offset: 0x130
	private readonly bool _shouldDisposeHttpClient; //Field offset: 0x138

	internal Uri Address
	{
		[CompilerGenerated]
		internal get { } //Length: 8
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	internal List<CallCredentials> CallCredentials
	{
		internal get { } //Length: 8
	}

	internal Dictionary<String, ICompressionProvider> CompressionProviders
	{
		[CompilerGenerated]
		internal get { } //Length: 8
	}

	internal bool Disposed
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	internal HttpHandlerType HttpHandlerType
	{
		[CompilerGenerated]
		internal get { } //Length: 8
	}

	internal HttpMessageInvoker HttpInvoker
	{
		[CompilerGenerated]
		internal get { } //Length: 8
	}

	internal Version HttpVersion
	{
		[CompilerGenerated]
		internal get { } //Length: 8
	}

	internal bool IsSecure
	{
		internal get { } //Length: 8
	}

	internal ILogger Logger
	{
		[CompilerGenerated]
		internal get { } //Length: 8
	}

	internal ILoggerFactory LoggerFactory
	{
		[CompilerGenerated]
		internal get { } //Length: 8
	}

	internal Nullable<Int32> MaxRetryAttempts
	{
		[CompilerGenerated]
		internal get { } //Length: 8
	}

	internal Nullable<Int64> MaxRetryBufferPerCallSize
	{
		[CompilerGenerated]
		internal get { } //Length: 12
	}

	internal Nullable<Int64> MaxRetryBufferSize
	{
		[CompilerGenerated]
		internal get { } //Length: 12
	}

	internal string MessageAcceptEncoding
	{
		[CompilerGenerated]
		internal get { } //Length: 8
	}

	internal Nullable<Int32> ReceiveMaxMessageSize
	{
		[CompilerGenerated]
		internal get { } //Length: 8
	}

	[Nullable(2)]
	internal ChannelRetryThrottling RetryThrottling
	{
		[CompilerGenerated]
		[NullableContext(2)]
		internal get { } //Length: 8
	}

	internal Nullable<Int32> SendMaxMessageSize
	{
		[CompilerGenerated]
		internal get { } //Length: 8
	}

	internal bool ThrowOperationCanceledOnCancellation
	{
		[CompilerGenerated]
		internal get { } //Length: 8
	}

	internal bool UnsafeUseInsecureChannelCallCredentials
	{
		[CompilerGenerated]
		internal get { } //Length: 8
	}

	internal GrpcChannel(Uri address, GrpcChannelOptions channelOptions) { }

	[CompilerGenerated]
	internal static InvalidOperationException <CreateChannelRetryThrottling>g__CreateException|92_0(string propertyName) { }

	private static HttpHandlerContext CalculateHandlerContext(ILogger logger, Uri address, bool isSecure, GrpcChannelOptions channelOptions) { }

	public virtual CallInvoker CreateCallInvoker() { }

	private ChannelRetryThrottling CreateChannelRetryThrottling(RetryThrottlingPolicy retryThrottling) { }

	private HttpMessageInvoker CreateInternalHttpInvoker(HttpMessageHandler handler) { }

	private GrpcMethodInfo CreateMethodInfo(IMethod method) { }

	private static Dictionary<MethodKey, MethodConfig> CreateServiceConfigMethods(ServiceConfig serviceConfig) { }

	public override void Dispose() { }

	internal void FinishActiveCall(IDisposable grpcCall) { }

	public static GrpcChannel ForAddress(Uri address, GrpcChannelOptions channelOptions) { }

	[CompilerGenerated]
	internal Uri get_Address() { }

	internal List<CallCredentials> get_CallCredentials() { }

	[CompilerGenerated]
	internal Dictionary<String, ICompressionProvider> get_CompressionProviders() { }

	[CompilerGenerated]
	internal bool get_Disposed() { }

	[CompilerGenerated]
	internal HttpHandlerType get_HttpHandlerType() { }

	[CompilerGenerated]
	internal HttpMessageInvoker get_HttpInvoker() { }

	[CompilerGenerated]
	internal Version get_HttpVersion() { }

	internal bool get_IsSecure() { }

	[CompilerGenerated]
	internal ILogger get_Logger() { }

	[CompilerGenerated]
	internal ILoggerFactory get_LoggerFactory() { }

	[CompilerGenerated]
	internal Nullable<Int32> get_MaxRetryAttempts() { }

	[CompilerGenerated]
	internal Nullable<Int64> get_MaxRetryBufferPerCallSize() { }

	[CompilerGenerated]
	internal Nullable<Int64> get_MaxRetryBufferSize() { }

	[CompilerGenerated]
	internal string get_MessageAcceptEncoding() { }

	[CompilerGenerated]
	internal Nullable<Int32> get_ReceiveMaxMessageSize() { }

	[CompilerGenerated]
	[NullableContext(2)]
	internal ChannelRetryThrottling get_RetryThrottling() { }

	[CompilerGenerated]
	internal Nullable<Int32> get_SendMaxMessageSize() { }

	[CompilerGenerated]
	internal bool get_ThrowOperationCanceledOnCancellation() { }

	[CompilerGenerated]
	internal bool get_UnsafeUseInsecureChannelCallCredentials() { }

	internal GrpcMethodInfo GetCachedGrpcMethodInfo(IMethod method) { }

	internal int GetRandomNumber(int minValue, int maxValue) { }

	internal void RegisterActiveCall(IDisposable grpcCall) { }

	internal void RemoveFromRetryBuffer(long messageSize) { }

	private static Dictionary<String, ICompressionProvider> ResolveCompressionProviders(IList<ICompressionProvider> compressionProviders) { }

	private void ResolveCredentials(GrpcChannelOptions channelOptions, out bool isSecure, out List<CallCredentials>& callCredentials) { }

	private MethodConfig ResolveMethodConfig(IMethod method) { }

	[CompilerGenerated]
	private void set_Disposed(bool value) { }

	internal bool TryAddToRetryBuffer(long messageSize) { }

	private void ValidateChannelCredentials() { }

	private bool ValidateWinHttpHandlerOperatingSystemVersion() { }

}

