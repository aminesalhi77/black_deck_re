namespace BlackDeck;

[NullableContext(1)]
public interface ICardPropertyValue
{

	public string PropertyName
	{
		 get { } //Length: 0
	}

	public CardPropertyType PropertyType
	{
		 get { } //Length: 0
	}

	public string ValueString
	{
		 get { } //Length: 0
	}

	public Type ValueType
	{
		 get { } //Length: 0
	}

	public string get_PropertyName() { }

	public CardPropertyType get_PropertyType() { }

	public string get_ValueString() { }

	public Type get_ValueType() { }

	public T GetValue() { }

}

