namespace Cysharp.Net.Http;

[Nullable(0)]
[NullableContext(2)]
internal class NativeClientSettings
{
	[CompilerGenerated]
	private Nullable<TimeSpan> <PoolIdleTimeout>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Nullable<UInt64> <MaxIdlePerHost>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private Nullable<Boolean> <Http2Only>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private Nullable<Boolean> <SkipCertificateVerification>k__BackingField; //Field offset: 0x32
	[CompilerGenerated]
	private ServerCertificateVerificationHandler <OnVerifyServerCertificate>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private string <RootCertificates>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private string <OverrideServerName>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private string <ClientAuthCertificates>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private string <ClientAuthKey>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private Nullable<UInt32> <Http2InitialStreamWindowSize>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private Nullable<UInt32> <Http2InitialConnectionWindowSize>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private Nullable<Boolean> <Http2AdaptiveWindow>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private Nullable<UInt32> <Http2MaxFrameSize>k__BackingField; //Field offset: 0x74
	[CompilerGenerated]
	private Nullable<TimeSpan> <ConnectTimeout>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private Nullable<TimeSpan> <Http2KeepAliveInterval>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private Nullable<TimeSpan> <Http2KeepAliveTimeout>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private Nullable<Boolean> <Http2KeepAliveWhileIdle>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private Nullable<UInt64> <Http2MaxConcurrentResetStreams>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private Nullable<UInt64> <Http2MaxSendBufferSize>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	private Nullable<UInt64> <Http2InitialMaxSendStreams>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	private string <UnixDomainSocketPath>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	private PipeOptions <ResponsePipeOptions>k__BackingField; //Field offset: 0xF0

	public string ClientAuthCertificates
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public string ClientAuthKey
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<TimeSpan> ConnectTimeout
	{
		[CompilerGenerated]
		 get { } //Length: 12
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<Boolean> Http2AdaptiveWindow
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<UInt32> Http2InitialConnectionWindowSize
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<UInt64> Http2InitialMaxSendStreams
	{
		[CompilerGenerated]
		 get { } //Length: 12
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<UInt32> Http2InitialStreamWindowSize
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<TimeSpan> Http2KeepAliveInterval
	{
		[CompilerGenerated]
		 get { } //Length: 12
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<TimeSpan> Http2KeepAliveTimeout
	{
		[CompilerGenerated]
		 get { } //Length: 12
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<Boolean> Http2KeepAliveWhileIdle
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<UInt64> Http2MaxConcurrentResetStreams
	{
		[CompilerGenerated]
		 get { } //Length: 12
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<UInt32> Http2MaxFrameSize
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<UInt64> Http2MaxSendBufferSize
	{
		[CompilerGenerated]
		 get { } //Length: 12
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<Boolean> Http2Only
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<UInt64> MaxIdlePerHost
	{
		[CompilerGenerated]
		 get { } //Length: 12
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public ServerCertificateVerificationHandler OnVerifyServerCertificate
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public string OverrideServerName
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<TimeSpan> PoolIdleTimeout
	{
		[CompilerGenerated]
		 get { } //Length: 12
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public PipeOptions ResponsePipeOptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public string RootCertificates
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<Boolean> SkipCertificateVerification
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public string UnixDomainSocketPath
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public NativeClientSettings() { }

	[NullableContext(1)]
	public NativeClientSettings Clone() { }

	[CompilerGenerated]
	public string get_ClientAuthCertificates() { }

	[CompilerGenerated]
	public string get_ClientAuthKey() { }

	[CompilerGenerated]
	public Nullable<TimeSpan> get_ConnectTimeout() { }

	[CompilerGenerated]
	public Nullable<Boolean> get_Http2AdaptiveWindow() { }

	[CompilerGenerated]
	public Nullable<UInt32> get_Http2InitialConnectionWindowSize() { }

	[CompilerGenerated]
	public Nullable<UInt64> get_Http2InitialMaxSendStreams() { }

	[CompilerGenerated]
	public Nullable<UInt32> get_Http2InitialStreamWindowSize() { }

	[CompilerGenerated]
	public Nullable<TimeSpan> get_Http2KeepAliveInterval() { }

	[CompilerGenerated]
	public Nullable<TimeSpan> get_Http2KeepAliveTimeout() { }

	[CompilerGenerated]
	public Nullable<Boolean> get_Http2KeepAliveWhileIdle() { }

	[CompilerGenerated]
	public Nullable<UInt64> get_Http2MaxConcurrentResetStreams() { }

	[CompilerGenerated]
	public Nullable<UInt32> get_Http2MaxFrameSize() { }

	[CompilerGenerated]
	public Nullable<UInt64> get_Http2MaxSendBufferSize() { }

	[CompilerGenerated]
	public Nullable<Boolean> get_Http2Only() { }

	[CompilerGenerated]
	public Nullable<UInt64> get_MaxIdlePerHost() { }

	[CompilerGenerated]
	public ServerCertificateVerificationHandler get_OnVerifyServerCertificate() { }

	[CompilerGenerated]
	public string get_OverrideServerName() { }

	[CompilerGenerated]
	public Nullable<TimeSpan> get_PoolIdleTimeout() { }

	[CompilerGenerated]
	public PipeOptions get_ResponsePipeOptions() { }

	[CompilerGenerated]
	public string get_RootCertificates() { }

	[CompilerGenerated]
	public Nullable<Boolean> get_SkipCertificateVerification() { }

	[CompilerGenerated]
	public string get_UnixDomainSocketPath() { }

	[CompilerGenerated]
	public void set_ClientAuthCertificates(string value) { }

	[CompilerGenerated]
	public void set_ClientAuthKey(string value) { }

	[CompilerGenerated]
	public void set_ConnectTimeout(Nullable<TimeSpan> value) { }

	[CompilerGenerated]
	public void set_Http2AdaptiveWindow(Nullable<Boolean> value) { }

	[CompilerGenerated]
	public void set_Http2InitialConnectionWindowSize(Nullable<UInt32> value) { }

	[CompilerGenerated]
	public void set_Http2InitialMaxSendStreams(Nullable<UInt64> value) { }

	[CompilerGenerated]
	public void set_Http2InitialStreamWindowSize(Nullable<UInt32> value) { }

	[CompilerGenerated]
	public void set_Http2KeepAliveInterval(Nullable<TimeSpan> value) { }

	[CompilerGenerated]
	public void set_Http2KeepAliveTimeout(Nullable<TimeSpan> value) { }

	[CompilerGenerated]
	public void set_Http2KeepAliveWhileIdle(Nullable<Boolean> value) { }

	[CompilerGenerated]
	public void set_Http2MaxConcurrentResetStreams(Nullable<UInt64> value) { }

	[CompilerGenerated]
	public void set_Http2MaxFrameSize(Nullable<UInt32> value) { }

	[CompilerGenerated]
	public void set_Http2MaxSendBufferSize(Nullable<UInt64> value) { }

	[CompilerGenerated]
	public void set_Http2Only(Nullable<Boolean> value) { }

	[CompilerGenerated]
	public void set_MaxIdlePerHost(Nullable<UInt64> value) { }

	[CompilerGenerated]
	public void set_OnVerifyServerCertificate(ServerCertificateVerificationHandler value) { }

	[CompilerGenerated]
	public void set_OverrideServerName(string value) { }

	[CompilerGenerated]
	public void set_PoolIdleTimeout(Nullable<TimeSpan> value) { }

	[CompilerGenerated]
	public void set_ResponsePipeOptions(PipeOptions value) { }

	[CompilerGenerated]
	public void set_RootCertificates(string value) { }

	[CompilerGenerated]
	public void set_SkipCertificateVerification(Nullable<Boolean> value) { }

	[CompilerGenerated]
	public void set_UnixDomainSocketPath(string value) { }

}

