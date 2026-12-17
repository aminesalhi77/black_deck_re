namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class DataSummonPanelConfig : IDataSummonPanelConfig, ISerializationCallbackReceiver
{
	[SerializeField]
	private string name; //Field offset: 0x10
	[SerializeField]
	[Space]
	private List<DataSummonItem> items; //Field offset: 0x18
	[SerializeField]
	private int price; //Field offset: 0x20
	[SerializeField]
	private int price10; //Field offset: 0x24
	private ObscuredInt _obscuredPrice; //Field offset: 0x28
	private ObscuredInt _obscuredPrice10; //Field offset: 0x3C

	[JsonProperty("items")]
	public override IReadOnlyList<IDataSummonItem> Items
	{
		 get { } //Length: 8
	}

	[JsonProperty("name")]
	public override string Name
	{
		 get { } //Length: 8
	}

	[JsonProperty("price")]
	public override int Price
	{
		 get { } //Length: 48
	}

	[JsonProperty("priceGem10")]
	public override int Price10
	{
		 get { } //Length: 48
	}

	public DataSummonPanelConfig() { }

	internal DataSummonPanelConfig(string name, List<DataSummonItem> items, int price, int price10 = -1) { }

	public override IReadOnlyList<IDataSummonItem> get_Items() { }

	public override string get_Name() { }

	public override int get_Price() { }

	public override int get_Price10() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

}

