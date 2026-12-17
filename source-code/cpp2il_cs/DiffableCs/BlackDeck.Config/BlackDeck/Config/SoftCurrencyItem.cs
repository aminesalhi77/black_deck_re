namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
internal class SoftCurrencyItem
{
	public string id; //Field offset: 0x10
	public bool isHidden; //Field offset: 0x18
	public PlaceOfReceipt[] places; //Field offset: 0x20
	public SerializableDateTimeUtc startTimeUtc; //Field offset: 0x28
	public SerializableDateTimeUtc endTimeUtc; //Field offset: 0x30
	public ResourceExchange resourceExchange; //Field offset: 0x38

	public SoftCurrencyItem() { }

}

