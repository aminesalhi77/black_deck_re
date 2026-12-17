using System;

namespace BlackDeck.Config;

[Serializable]
internal class SummonPriceRaw
{
	public bool isPriceGem;

	public string regularPrice;

	public string elitePrice;

	public string heroPrice;

	public string premiumPrice;
}
