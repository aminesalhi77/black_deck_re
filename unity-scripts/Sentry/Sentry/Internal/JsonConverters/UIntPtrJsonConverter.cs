using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Sentry.Internal.JsonConverters;

internal class UIntPtrJsonConverter : JsonConverter<UIntPtr>
{
	public override void Write(Utf8JsonWriter writer, UIntPtr value, JsonSerializerOptions options)
	{
	}
}
