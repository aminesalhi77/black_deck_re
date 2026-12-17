namespace Grpc.Net.Client.Internal.Configuration;

[Nullable(0)]
[NullableContext(1)]
internal static class ConvertHelpers
{

	[NullableContext(2)]
	public static Nullable<TimeSpan> ConvertDurationText(string text) { }

	public static string ConvertStatusCode(StatusCode statusCode) { }

	public static StatusCode ConvertStatusCode(string statusCode) { }

	[NullableContext(2)]
	public static string ToDurationText(Nullable<TimeSpan> value) { }

}

