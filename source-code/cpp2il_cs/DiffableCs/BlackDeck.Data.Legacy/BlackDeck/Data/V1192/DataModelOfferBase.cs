namespace BlackDeck.Data.V1192;

[Nullable(0)]
[NullableContext(1)]
public abstract class DataModelOfferBase
{
	[CompilerGenerated]
	private string <id>k__BackingField; //Field offset: 0x10

	[JsonProperty("Id")]
	public private string id
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public DataModelOfferBase() { }

	public DataModelOfferBase(string id, List<DataModelItem> items) { }

	[CompilerGenerated]
	public string get_id() { }

	[CompilerGenerated]
	private void set_id(string value) { }

}

