namespace BlackDeck;

[NullableContext(1)]
public interface IDataSheet
{

	public string ContentsSheetID
	{
		 get { } //Length: 0
	}

	public string Name
	{
		 get { } //Length: 0
	}

	public string TableID
	{
		 get { } //Length: 0
	}

	public string get_ContentsSheetID() { }

	public string get_Name() { }

	public string get_TableID() { }

}

