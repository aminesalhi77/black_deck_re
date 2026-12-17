namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class SayKitNetworkConfig
{
	public string CdnEndpoint; //Field offset: 0x10
	public NetworkMode NetworkMode; //Field offset: 0x18
	public long SyncDelayOnTopLiveops; //Field offset: 0x20
	public bool PlayfabRequestCompression; //Field offset: 0x28
	public int PlayFabRequestDelay; //Field offset: 0x2C
	public string NakamaScheme; //Field offset: 0x30
	public string NakamaServerKey; //Field offset: 0x38
	public string NakamaServerAddress; //Field offset: 0x40
	public int NakamaServerPort; //Field offset: 0x48
	public int NakamaRequestDelay; //Field offset: 0x4C
	public int NakamaTimeout; //Field offset: 0x50
	public int NakamaRetryDelay; //Field offset: 0x54
	public int NakamaRetryCount; //Field offset: 0x58
	public bool NakamaWebSocketAlternative; //Field offset: 0x5C
	public int NakamaWebSocketKeepAlive; //Field offset: 0x60
	public int NakamaWebSocketSendTimeout; //Field offset: 0x64
	public int NakamaWebSocketMessageSize; //Field offset: 0x68
	public bool NakamaHttpClient; //Field offset: 0x6C
	public bool NakamaAdvanceAdapter; //Field offset: 0x6D
	public bool NakamaHttpClientUseCompression; //Field offset: 0x6E
	public bool NakamaSecure; //Field offset: 0x6F
	public List<Int32> LogGroups; //Field offset: 0x70
	public bool NakamaAgressiveRetry; //Field offset: 0x78
	public int NakamaSocketRetry; //Field offset: 0x7C
	public int NakamaSocketRetryCount; //Field offset: 0x80
	public string TimeURL; //Field offset: 0x88
	public string ConfigsGetStartupURL; //Field offset: 0x90
	public int ConfigsGetStartupRetryLimit; //Field offset: 0x98
	public int ConfigsGetStartupCooldown; //Field offset: 0x9C
	public int NakamaMailLimitPerRequest; //Field offset: 0xA0
	public int NakamaMailTimeLimit; //Field offset: 0xA4
	public int NakamaServerTimeDelay; //Field offset: 0xA8
	public bool IsSkippingRequestsEnabled; //Field offset: 0xAC
	public string NakamaGrpcServerURL; //Field offset: 0xB0
	public bool IsNakamaGrpc; //Field offset: 0xB8
	public string LoadBalancerURL; //Field offset: 0xC0
	public bool IsLoadBalancer; //Field offset: 0xC8
	public string ExcludedRetryRpcRequests; //Field offset: 0xD0
	public bool GrpcSetup; //Field offset: 0xD8
	public int GrpcConnectTimeoutSeconds; //Field offset: 0xDC
	public int GrpcPoolIdleSeconds; //Field offset: 0xE0
	public int GrpcHttp2KeepAliveIntervalSeconds; //Field offset: 0xE4
	public int GrpcHttp2KeepAliveTimeoutSeconds; //Field offset: 0xE8
	public bool GrpcHttp2KeepAliveWhileIdle; //Field offset: 0xEC
	public ulong GrpcMaxIdlePerHost; //Field offset: 0xF0
	public ulong GrpcHttp2InitialMaxSendStreams; //Field offset: 0xF8
	public bool GrpcHttp2AdaptiveWindow; //Field offset: 0x100
	public bool PipeSetup; //Field offset: 0x101
	public bool PipeReaderShedulerInline; //Field offset: 0x102
	public bool PipeWriterShedulerInline; //Field offset: 0x103
	public int PipePauseWriterThreshold; //Field offset: 0x104
	public int PipeResumeWriterThreshold; //Field offset: 0x108
	public bool PipeUseSynchronizationContext; //Field offset: 0x10C

	public SayKitNetworkConfig() { }

}

