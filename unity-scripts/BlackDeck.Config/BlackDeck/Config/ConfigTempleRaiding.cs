using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

public class ConfigTempleRaiding : BaseConfig, IConfigTempleRaiding
{
	[SerializeField]
	[FromCsv("CurrencyCategory")]
	private string currencyCategory;

	[SerializeField]
	[FromCsv("Currency")]
	private ConfigEnums.ResourceType currency;

	[SerializeField]
	[FromCsv("RandomLootPackage")]
	private string randomLootPackage;

	[SerializeField]
	[FromCsv("RandomLootDropRate")]
	private float randomLootDropRate;

	[SerializeField]
	[FromCsv("ShopCategory")]
	private string shopCategory;

	[FromCsv("StartCurrencyValue")]
	[SerializeField]
	private int startCurrencyValue;

	[FromCsv("CompensationCurrency")]
	[SerializeField]
	private ConfigEnums.ResourceType compensationCurrency;

	[FromCsv("CompensationRate")]
	[SerializeField]
	private float compensationRate;

	[SerializeField]
	private ConfigTempleRaidingStage[] stages;

	public ConfigEnums.ResourceType Currency => ConfigEnums.ResourceType.Experience;

	public string CurrencyCategory => null;

	public IReadOnlyList<IConfigTempleRaidingStage> Stages => null;

	public string RandomLootPackage => null;

	public float RandomLootDropRate => 0f;

	public string ShopCategory => null;

	public int StartCurrencyValue => 0;

	public ConfigEnums.ResourceType CompensationCurrency => ConfigEnums.ResourceType.Experience;

	public float CompensationRate => 0f;
}
