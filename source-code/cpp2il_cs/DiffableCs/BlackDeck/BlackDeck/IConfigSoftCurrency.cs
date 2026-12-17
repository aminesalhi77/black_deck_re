namespace BlackDeck;

[NullableContext(1)]
public interface IConfigSoftCurrency
{

	public bool HasSoftCurrency(string softCurrency) { }

	public bool IsHidden(string softCurrency) { }

	public bool IsSoftCurrencyExpire(string softCurrency, DateTime currentTime, out ResourceExchange resourceExchange) { }

	public IEnumerable<PlaceOfReceipt> PlacesOfReceipt(string softCurrency) { }

	public bool TryGetResourceExchange(string softCurrency, out ResourceExchange resourceExchange) { }

}

