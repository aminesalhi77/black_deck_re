namespace BlackDeck.Config;

public class MarketSlotConfig : IConfigMarketSlot, ISerializationCallbackReceiver
{
	[FromCsv("Unlock type")]
	[SerializeField]
	private ResourceType resourceType; //Field offset: 0x10
	[FromCsv("Unlock price")]
	[SerializeField]
	private int price; //Field offset: 0x14
	private ObscuredInt _obscuredResourceType; //Field offset: 0x18
	private ObscuredInt _obscuredPrice; //Field offset: 0x2C

	private override int BlackDeck.IConfigMarketSlot.Price
	{
		private get { } //Length: 48
	}

	private override ResourceType BlackDeck.IConfigMarketSlot.ResourceType
	{
		private get { } //Length: 48
	}

	public MarketSlotConfig() { }

	private override int BlackDeck.IConfigMarketSlot.get_Price() { }

	private override ResourceType BlackDeck.IConfigMarketSlot.get_ResourceType() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

}

