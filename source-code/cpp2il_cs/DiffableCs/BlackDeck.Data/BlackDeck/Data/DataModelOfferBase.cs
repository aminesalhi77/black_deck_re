namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
public abstract class DataModelOfferBase : DataModelBase, IDataOfferBase
{
	[CompilerGenerated]
	private string <id>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private IReadOnlyList<IDataModelItem> <Items>k__BackingField; //Field offset: 0x18
	[Nullable(2)]
	private IOfferConfig _config; //Field offset: 0x20

	[JsonIgnore]
	private override string BlackDeck.IDataOfferBase.Id
	{
		private get { } //Length: 8
	}

	[JsonProperty("Id")]
	public internal string id
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	[JsonIgnore]
	public internal override IReadOnlyList<IDataModelItem> Items
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	protected DataModelOfferBase() { }

	protected DataModelOfferBase(string id, List<DataModelItem> items) { }

	private override string BlackDeck.IDataOfferBase.get_Id() { }

	[CompilerGenerated]
	public string get_id() { }

	[CompilerGenerated]
	public override IReadOnlyList<IDataModelItem> get_Items() { }

	public override IOfferConfig GetConfig() { }

	[CompilerGenerated]
	internal void set_id(string value) { }

	[CompilerGenerated]
	internal void set_Items(IReadOnlyList<IDataModelItem> value) { }

	public void SetItems(List<DataModelItem> newItems) { }

}

