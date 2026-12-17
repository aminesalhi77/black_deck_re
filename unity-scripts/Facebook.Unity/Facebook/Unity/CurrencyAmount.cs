namespace Facebook.Unity;

public class CurrencyAmount
{
	public string Amount { get; private set; }

	public string Currency { get; private set; }

	internal CurrencyAmount(string amount, string currency)
	{
	}

	public override string ToString()
	{
		return null;
	}
}
