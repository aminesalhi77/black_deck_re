namespace BlackDeck.Config;

public class MarketRefreshConfig : IConfigRefreshMarket, ISerializationCallbackReceiver
{
	[FromCsv("Refresh minutes")]
	[SerializeField]
	internal int cooldown; //Field offset: 0x10
	[FromCsv("Refresh price gems")]
	[SerializeField]
	internal int price; //Field offset: 0x14
	private ObscuredInt _obscuredPrice; //Field offset: 0x18

	private override int BlackDeck.IConfigRefreshMarket.Cooldown
	{
		private get { } //Length: 8
	}

	private override int BlackDeck.IConfigRefreshMarket.Price
	{
		private get { } //Length: 48
	}

	public MarketRefreshConfig() { }

	private override int BlackDeck.IConfigRefreshMarket.get_Cooldown() { }

	private override int BlackDeck.IConfigRefreshMarket.get_Price() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

}

