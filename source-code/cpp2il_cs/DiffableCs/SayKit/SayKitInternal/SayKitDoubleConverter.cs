namespace SayKitInternal;

[Nullable(0)]
[NullableContext(1)]
public class SayKitDoubleConverter : CustomCreationConverter<Double>
{

	public SayKitDoubleConverter() { }

	public virtual double Create(Type objectType) { }

	public virtual object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer) { }

}

