namespace BlackDeck.Data.V1192;

[Nullable(0)]
[NullableContext(1)]
public sealed class DataModelShopPack
{
	[CompilerGenerated]
	private string <Id>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private long <UpdateTime>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private int <CountBuys>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private bool <IsShowAlert>k__BackingField; //Field offset: 0x24

	[JsonProperty("c")]
	public int CountBuys
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("i")]
	public string Id
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("a")]
	public bool IsShowAlert
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	[JsonProperty("u")]
	public long UpdateTime
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonConstructor]
	public DataModelShopPack() { }

	public DataModelShopPack(string id) { }

	[CompilerGenerated]
	public int get_CountBuys() { }

	[CompilerGenerated]
	public string get_Id() { }

	[CompilerGenerated]
	public bool get_IsShowAlert() { }

	[CompilerGenerated]
	public long get_UpdateTime() { }

	[CompilerGenerated]
	public void set_CountBuys(int value) { }

	[CompilerGenerated]
	public void set_Id(string value) { }

	[CompilerGenerated]
	public void set_IsShowAlert(bool value) { }

	[CompilerGenerated]
	public void set_UpdateTime(long value) { }

}

