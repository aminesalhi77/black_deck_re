namespace BlackDeck;

[NullableContext(1)]
public interface ICardDifference
{

	public int DifferenceSign
	{
		 get { } //Length: 0
	}

	public string DifferenceString
	{
		 get { } //Length: 0
	}

	public string PropertyName
	{
		 get { } //Length: 0
	}

	public CardPropertyType PropertyType
	{
		 get { } //Length: 0
	}

	public Type ValueType
	{
		 get { } //Length: 0
	}

	public int get_DifferenceSign() { }

	public string get_DifferenceString() { }

	public string get_PropertyName() { }

	public CardPropertyType get_PropertyType() { }

	public Type get_ValueType() { }

	public T GetDifference() { }

	public ICardPropertyValue GetFirstValue() { }

	public ICardPropertyValue<T> GetFirstValue() { }

	public ICardPropertyValue GetSecondValue() { }

	public ICardPropertyValue<T> GetSecondValue() { }

}

