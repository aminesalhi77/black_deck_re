using System;
using System.Collections.Generic;

namespace BlackDeck;

[Serializable]
public class SayKitNetworkConfig
{
	public string CdnEndpoint;

	public NetworkMode NetworkMode;

	public long SyncDelayOnTopLiveops;

	public bool PlayfabRequestCompression;

	public int PlayFabRequestDelay;

	public string NakamaScheme;

	public string NakamaServerKey;

	public string NakamaServerAddress;

	public int NakamaServerPort;

	public int NakamaRequestDelay;

	public int NakamaTimeout;

	public int NakamaRetryDelay;

	public int NakamaRetryCount;

	public bool NakamaWebSocketAlternative;

	public int NakamaWebSocketKeepAlive;

	public int NakamaWebSocketSendTimeout;

	public int NakamaWebSocketMessageSize;

	public bool NakamaHttpClient;

	public bool NakamaAdvanceAdapter;

	public bool NakamaHttpClientUseCompression;

	public bool NakamaSecure;

	public List<int> LogGroups;

	public bool NakamaAgressiveRetry;

	public int NakamaSocketRetry;

	public int NakamaSocketRetryCount;

	public string TimeURL;

	public string ConfigsGetStartupURL;

	public int ConfigsGetStartupRetryLimit;

	public int ConfigsGetStartupCooldown;

	public int NakamaMailLimitPerRequest;

	public int NakamaMailTimeLimit;

	public int NakamaServerTimeDelay;

	public bool IsSkippingRequestsEnabled;

	public string NakamaGrpcServerURL;

	public bool IsNakamaGrpc;

	public string LoadBalancerURL;

	public bool IsLoadBalancer;

	public string ExcludedRetryRpcRequests;

	public bool GrpcSetup;

	public int GrpcConnectTimeoutSeconds;

	public int GrpcPoolIdleSeconds;

	public int GrpcHttp2KeepAliveIntervalSeconds;

	public int GrpcHttp2KeepAliveTimeoutSeconds;

	public bool GrpcHttp2KeepAliveWhileIdle;

	public ulong GrpcMaxIdlePerHost;

	public ulong GrpcHttp2InitialMaxSendStreams;

	public bool GrpcHttp2AdaptiveWindow;

	public bool PipeSetup;

	public bool PipeReaderShedulerInline;

	public bool PipeWriterShedulerInline;

	public int PipePauseWriterThreshold;

	public int PipeResumeWriterThreshold;

	public bool PipeUseSynchronizationContext;
}
