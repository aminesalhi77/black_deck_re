namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public sealed class DataOperation : IDataOperation
{
	[JsonProperty("id")]
	private string _id; //Field offset: 0x10
	[JsonProperty("values")]
	private readonly Dictionary<String, Int64> values; //Field offset: 0x18

	public override string Id
	{
		 get { } //Length: 8
	}

	public override IReadOnlyDictionary<String, Int64> Values
	{
		 get { } //Length: 8
	}

	[JsonConstructor]
	public DataOperation() { }

	public DataOperation(string id) { }

	public void AddValue(string key, long value) { }

	public override string get_Id() { }

	public override IReadOnlyDictionary<String, Int64> get_Values() { }

}

