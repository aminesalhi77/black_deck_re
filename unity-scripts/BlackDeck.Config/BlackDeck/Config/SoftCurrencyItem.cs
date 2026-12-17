using System;

namespace BlackDeck.Config;

[Serializable]
internal class SoftCurrencyItem
{
	public string id;

	public bool isHidden;

	public PlaceOfReceipt[] places;

	public SerializableDateTimeUtc startTimeUtc;

	public SerializableDateTimeUtc endTimeUtc;

	public ResourceExchange resourceExchange;
}
