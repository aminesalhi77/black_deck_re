namespace BlackDeck.UI;

[NullableContext(1)]
public interface ICleanNameProvider
{

	public string CleanName
	{
		 get { } //Length: 1196
	}

	public string Name
	{
		 get { } //Length: 0
	}

	public string get_CleanName() { }

	public string get_Name() { }

}

