using System;

namespace BlackDeck.Feature;

public class PriceFormat
{
	public IFormatProvider? FormatProvider { get; private set; }

	public void InitCultureInfo(string? isoCurrencyCode)
	{
	}

	public bool TryFormatPrice(float price, out string stringValue)
	{
		stringValue = null;
		return false;
	}

	public bool TryFormatPrice(decimal price, out string stringValue)
	{
		stringValue = null;
		return false;
	}
}
