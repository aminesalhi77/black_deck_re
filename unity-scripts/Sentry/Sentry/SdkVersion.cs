using System;
using System.Collections.Concurrent;
using System.ComponentModel;
using System.Text.Json;
using Sentry.Extensibility;

namespace Sentry;

public sealed class SdkVersion : ISentryJsonSerializable
{
	private static readonly Lazy<SdkVersion> InstanceLazy;

	internal static SdkVersion Instance => null;

	internal ConcurrentBag<SentryPackage> InternalPackages { get; set; }

	internal ConcurrentBag<string> Integrations { get; set; }

	public string? Name
	{
		get;
		[EditorBrowsable(EditorBrowsableState.Never)]
		set;
	}

	public string? Version
	{
		get;
		[EditorBrowsable(EditorBrowsableState.Never)]
		set;
	}

	public void AddPackage(string name, string version)
	{
	}

	internal void AddPackage(SentryPackage package)
	{
	}

	public void AddIntegration(string integration)
	{
	}

	public void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger? logger)
	{
	}

	public static SdkVersion FromJson(JsonElement json)
	{
		return null;
	}
}
