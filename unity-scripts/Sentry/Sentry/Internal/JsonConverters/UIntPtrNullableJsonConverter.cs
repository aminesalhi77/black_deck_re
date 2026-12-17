using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Sentry.Internal.JsonConverters;

internal class UIntPtrNullableJsonConverter : JsonConverter<UIntPtr?>
{
	public override void Write(Utf8JsonWriter writer, UIntPtr? value, JsonSerializerOptions options)
	{
	}
}
