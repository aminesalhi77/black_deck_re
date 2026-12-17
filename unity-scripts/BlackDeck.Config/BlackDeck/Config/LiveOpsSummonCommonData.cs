using UnityEngine;

namespace BlackDeck.Config;

internal class LiveOpsSummonCommonData
{
	[FromCsv("%LocalizationKey")]
	public string localizationKey;

	[FromCsv("SpacialTileBackground")]
	public string spacialTileBackground;

	[FromCsv("SpacialIcon")]
	public string spacialIcon;

	[FromCsv("SpacialBackground")]
	public string spacialBackground;

	[FromCsv("BackgroundColor")]
	public Color backgroundColor;

	[FromCsv("ShadowColor")]
	public Color shadowColor;

	[FromCsv("ImageShadowColor")]
	public Color imageShadowColor;

	[FromCsv("Price1")]
	public int price1;

	[FromCsv("Price10")]
	public int price10;

	[FromCsv("FeaturedCurrencyName")]
	public string summonResourceType;

	[FromCsv("FeaturedCurrencyCategory")]
	public string featuredCurrencyCategory;

	[FromCsv("FeaturedCurrencyPrice")]
	public int featuredCurrencyPrice;

	[FromCsv("Chip3DName")]
	public string chip3DName;

	[FromCsv("GoPlaces")]
	public string goPlaces;
}
