namespace BlackDeck;

[NullableContext(1)]
public interface IPropertyLocalizationKey
{

	public string Key
	{
		 get { } //Length: 0
	}

	public string LeftValue
	{
		 get { } //Length: 0
	}

	public CardPropertyType Property
	{
		 get { } //Length: 0
	}

	public string RightValue
	{
		 get { } //Length: 0
	}

	public string get_Key() { }

	public string get_LeftValue() { }

	public CardPropertyType get_Property() { }

	public string get_RightValue() { }

}

