namespace BlackDeck;

[AttributeUsage(384)]
[Nullable(0)]
[NullableContext(1)]
public class FromCsvAttribute : Attribute
{
	public string FieldName; //Field offset: 0x10

	public FromCsvAttribute(string fieldName) { }

	public FromCsvAttribute() { }

}

