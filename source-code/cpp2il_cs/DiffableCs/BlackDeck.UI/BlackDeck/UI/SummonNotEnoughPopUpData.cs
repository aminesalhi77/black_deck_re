namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class SummonNotEnoughPopUpData : WindowData
{
	public IFeatureSummon FeatureSummon; //Field offset: 0x10
	public IFeatureResources FeatureResources; //Field offset: 0x18
	public string SummonType; //Field offset: 0x20
	public string SummonName; //Field offset: 0x28
	public int Amount; //Field offset: 0x30
	public string ChipCurrency; //Field offset: 0x38
	public int ChipPrice; //Field offset: 0x40
	public int GemSummonPrice; //Field offset: 0x44
	public int GemSummonPriceX10; //Field offset: 0x48

	public SummonNotEnoughPopUpData() { }

}

