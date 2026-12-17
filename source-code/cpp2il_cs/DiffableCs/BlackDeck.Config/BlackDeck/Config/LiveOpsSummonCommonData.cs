namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
internal class LiveOpsSummonCommonData
{
	[FromCsv("%LocalizationKey")]
	public string localizationKey; //Field offset: 0x10
	[FromCsv("SpacialTileBackground")]
	public string spacialTileBackground; //Field offset: 0x18
	[FromCsv("SpacialIcon")]
	public string spacialIcon; //Field offset: 0x20
	[FromCsv("SpacialBackground")]
	public string spacialBackground; //Field offset: 0x28
	[FromCsv("BackgroundColor")]
	public Color backgroundColor; //Field offset: 0x30
	[FromCsv("ShadowColor")]
	public Color shadowColor; //Field offset: 0x40
	[FromCsv("ImageShadowColor")]
	public Color imageShadowColor; //Field offset: 0x50
	[FromCsv("Price1")]
	public int price1; //Field offset: 0x60
	[FromCsv("Price10")]
	public int price10; //Field offset: 0x64
	[FromCsv("FeaturedCurrencyName")]
	public string summonResourceType; //Field offset: 0x68
	[FromCsv("FeaturedCurrencyCategory")]
	public string featuredCurrencyCategory; //Field offset: 0x70
	[FromCsv("FeaturedCurrencyPrice")]
	public int featuredCurrencyPrice; //Field offset: 0x78
	[FromCsv("Chip3DName")]
	public string chip3DName; //Field offset: 0x80
	[FromCsv("GoPlaces")]
	public string goPlaces; //Field offset: 0x88

	public LiveOpsSummonCommonData() { }

}

