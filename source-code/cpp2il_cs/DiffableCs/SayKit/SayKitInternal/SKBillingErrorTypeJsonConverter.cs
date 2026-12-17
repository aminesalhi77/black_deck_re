namespace SayKitInternal;

[Nullable(0)]
[NullableContext(1)]
public class SKBillingErrorTypeJsonConverter : JsonConverter<SKBillingErrorType>
{

	public SKBillingErrorTypeJsonConverter() { }

	private static SKBillingErrorType FromString(string type) { }

	public virtual SKBillingErrorType ReadJson(JsonReader reader, Type objectType, SKBillingErrorType existingValue, bool hasExistingValue, JsonSerializer serializer) { }

	private static string ToSerializedString(SKBillingErrorType type) { }

	public virtual void WriteJson(JsonWriter writer, SKBillingErrorType value, JsonSerializer serializer) { }

}

