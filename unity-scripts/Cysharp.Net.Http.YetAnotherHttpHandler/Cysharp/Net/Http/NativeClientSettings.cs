using System;
using System.IO.Pipelines;

namespace Cysharp.Net.Http;

internal class NativeClientSettings
{
	public TimeSpan? PoolIdleTimeout { get; set; }

	public ulong? MaxIdlePerHost { get; set; }

	public bool? Http2Only { get; set; }

	public bool? SkipCertificateVerification { get; set; }

	public ServerCertificateVerificationHandler? OnVerifyServerCertificate { get; set; }

	public string? RootCertificates { get; set; }

	public string? OverrideServerName { get; set; }

	public string? ClientAuthCertificates { get; set; }

	public string? ClientAuthKey { get; set; }

	public uint? Http2InitialStreamWindowSize { get; set; }

	public uint? Http2InitialConnectionWindowSize { get; set; }

	public bool? Http2AdaptiveWindow { get; set; }

	public uint? Http2MaxFrameSize { get; set; }

	public TimeSpan? ConnectTimeout { get; set; }

	public TimeSpan? Http2KeepAliveInterval { get; set; }

	public TimeSpan? Http2KeepAliveTimeout { get; set; }

	public bool? Http2KeepAliveWhileIdle { get; set; }

	public ulong? Http2MaxConcurrentResetStreams { get; set; }

	public ulong? Http2MaxSendBufferSize { get; set; }

	public ulong? Http2InitialMaxSendStreams { get; set; }

	public string? UnixDomainSocketPath { get; set; }

	public PipeOptions? ResponsePipeOptions { get; set; }

	public NativeClientSettings Clone()
	{
		return null;
	}
}
