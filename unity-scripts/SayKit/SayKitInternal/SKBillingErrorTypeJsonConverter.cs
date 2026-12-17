using System;
using Newtonsoft.Json;

namespace SayKitInternal;

public class SKBillingErrorTypeJsonConverter : JsonConverter<SKBillingErrorType>
{
	private static SKBillingErrorType FromString(string type)
	{
		return SKBillingErrorType.Unknown;
	}

	private static string ToSerializedString(SKBillingErrorType type)
	{
		return null;
	}

	public override SKBillingErrorType ReadJson(JsonReader reader, Type objectType, SKBillingErrorType existingValue, bool hasExistingValue, JsonSerializer serializer)
	{
		return SKBillingErrorType.Unknown;
	}

	public override void WriteJson(JsonWriter writer, SKBillingErrorType value, JsonSerializer serializer)
	{
	}
}
