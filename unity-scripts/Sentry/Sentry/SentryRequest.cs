using System.Collections.Generic;
using System.Text.Json;
using Sentry.Extensibility;

namespace Sentry;

public sealed class SentryRequest : ISentryJsonSerializable
{
	internal Dictionary<string, string>? InternalEnv { get; private set; }

	internal Dictionary<string, string>? InternalOther { get; private set; }

	internal Dictionary<string, string>? InternalHeaders { get; private set; }

	public string? Url { get; set; }

	public string? Method { get; set; }

	public string? ApiTarget { get; set; }

	public object? Data { get; set; }

	public string? QueryString { get; set; }

	public string? Cookies { get; set; }

	public IDictionary<string, string> Headers => null;

	public IDictionary<string, string> Env => null;

	public IDictionary<string, string> Other => null;

	internal void CopyTo(SentryRequest? request)
	{
	}

	public void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger? logger)
	{
	}

	public static SentryRequest FromJson(JsonElement json)
	{
		return null;
	}
}
