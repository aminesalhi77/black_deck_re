using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Sentry.Internal.JsonConverters;

internal class IntPtrNullableJsonConverter : JsonConverter<IntPtr?>
{
	public override void Write(Utf8JsonWriter writer, IntPtr? value, JsonSerializerOptions options)
	{
	}
}
