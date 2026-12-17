namespace BlackDeck.Config;

public class BasePriceConfig : ISerializationCallbackReceiver
{
	[FromCsv("Sell Coin")]
	[SerializeField]
	private int sellCoin; //Field offset: 0x10
	[FromCsv("Buy Coin")]
	[SerializeField]
	private int buyCoin; //Field offset: 0x14
	private ObscuredInt _obscuredSellCoin; //Field offset: 0x18
	private ObscuredInt _obscuredBuyCoin; //Field offset: 0x2C

	public int BuyCoin
	{
		 get { } //Length: 48
	}

	public int SellCoin
	{
		 get { } //Length: 48
	}

	public BasePriceConfig() { }

	public int get_BuyCoin() { }

	public int get_SellCoin() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

}

