namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public abstract class ObscuredConverterBase : JsonConverter
{
	private static HashSet<Type> _canConvert; //Field offset: 0x0

	protected ObscuredConverterBase() { }

	public virtual bool CanConvert(Type objectType) { }

}

