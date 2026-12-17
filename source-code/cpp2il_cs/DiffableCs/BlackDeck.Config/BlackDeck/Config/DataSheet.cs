namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class DataSheet : IDataSheet
{
	[SerializeField]
	private string name; //Field offset: 0x10
	[SerializeField]
	private string tableID; //Field offset: 0x18
	[SerializeField]
	private string contentsSheetID; //Field offset: 0x20

	public override string ContentsSheetID
	{
		 get { } //Length: 8
	}

	public override string Name
	{
		 get { } //Length: 8
	}

	public override string TableID
	{
		 get { } //Length: 8
	}

	public DataSheet(string name, string tableID, string contentsSheetID) { }

	public override string get_ContentsSheetID() { }

	public override string get_Name() { }

	public override string get_TableID() { }

}

