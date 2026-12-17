namespace BlackDeck.Config;

public class MarketPriceWeightConfig : IConfigMarketPriceWeight, ISerializationCallbackReceiver
{
	[FromCsv("Price")]
	[SerializeField]
	private int price; //Field offset: 0x10
	[FromCsv("Weight")]
	[SerializeField]
	private int weight; //Field offset: 0x14
	private ObscuredInt _obscuredPrice; //Field offset: 0x18
	private ObscuredInt _obscuredWeight; //Field offset: 0x2C

	public override int Price
	{
		 get { } //Length: 48
	}

	public override int Weight
	{
		 get { } //Length: 48
	}

	public MarketPriceWeightConfig(int price, int weight) { }

	public override int get_Price() { }

	public override int get_Weight() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

}

