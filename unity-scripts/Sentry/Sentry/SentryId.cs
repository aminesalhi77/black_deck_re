using System;
using System.Text.Json;
using Sentry.Extensibility;

namespace Sentry;

public readonly struct SentryId(Guid guid) : IEquatable<SentryId>, ISentryJsonSerializable
{
	private readonly Guid _guid = default;

	public static readonly SentryId Empty;

	public override string ToString()
	{
		return null;
	}

	public bool Equals(SentryId other)
	{
		return false;
	}

	public override bool Equals(object? obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static SentryId Create()
	{
		return default;
	}

	public void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger? logger)
	{
	}

	public static SentryId Parse(string value)
	{
		return default;
	}

	public static SentryId FromJson(JsonElement json)
	{
		return default;
	}

	public static bool operator ==(SentryId left, SentryId right)
	{
		return false;
	}

	public static bool operator !=(SentryId left, SentryId right)
	{
		return false;
	}
}
