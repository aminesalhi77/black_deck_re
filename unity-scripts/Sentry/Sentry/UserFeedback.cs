using System.Text.Json;
using Sentry.Extensibility;

namespace Sentry;

public sealed class UserFeedback : ISentryJsonSerializable
{
	public SentryId EventId { get; }

	public string? Name { get; }

	public string? Email { get; }

	public string? Comments { get; }

	public UserFeedback(SentryId eventId, string? name, string? email, string? comments)
	{
	}

	public void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger? logger)
	{
	}

	public static UserFeedback FromJson(JsonElement json)
	{
		return null;
	}
}
