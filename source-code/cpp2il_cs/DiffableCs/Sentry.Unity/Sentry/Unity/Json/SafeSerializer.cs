namespace Sentry.Unity.Json;

internal static class SafeSerializer
{

	[NullableContext(2)]
	public static string SerializeSafely(object value, IDiagnosticLogger logger = null) { }

}

