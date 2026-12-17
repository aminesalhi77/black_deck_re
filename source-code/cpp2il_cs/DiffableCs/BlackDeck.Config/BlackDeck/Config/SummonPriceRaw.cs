namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
internal class SummonPriceRaw
{
	public bool isPriceGem; //Field offset: 0x10
	public string regularPrice; //Field offset: 0x18
	public string elitePrice; //Field offset: 0x20
	public string heroPrice; //Field offset: 0x28
	public string premiumPrice; //Field offset: 0x30

	public SummonPriceRaw() { }

}

