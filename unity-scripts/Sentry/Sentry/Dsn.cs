using System;

namespace Sentry;

internal sealed class Dsn
{
	private readonly string ProjectId;

	private readonly string? Path;

	public string Source { get; }

	public string? SecretKey { get; }

	public string PublicKey { get; }

	private Uri ApiBaseUri { get; }

	private Dsn(string source, string projectId, string? path, string? secretKey, string publicKey, Uri apiBaseUri)
	{
	}

	public Uri GetEnvelopeEndpointUri()
	{
		return null;
	}

	public override string ToString()
	{
		return null;
	}

	public static bool IsDisabled(string? dsn)
	{
		return false;
	}

	public static Dsn Parse(string dsn)
	{
		return null;
	}
}
