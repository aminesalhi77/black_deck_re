namespace BlackDeck;

[NullableContext(1)]
public interface IConfigConverterItem
{

	public string Category
	{
		 get { } //Length: 0
	}

	public string Id
	{
		 get { } //Length: 0
	}

	public int InputAmount
	{
		 get { } //Length: 0
	}

	public ResourceType InputResource
	{
		 get { } //Length: 0
	}

	public int OutputAmount
	{
		 get { } //Length: 0
	}

	public ResourceType OutputResource
	{
		 get { } //Length: 0
	}

	public string get_Category() { }

	public string get_Id() { }

	public int get_InputAmount() { }

	public ResourceType get_InputResource() { }

	public int get_OutputAmount() { }

	public ResourceType get_OutputResource() { }

}

