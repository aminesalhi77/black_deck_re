namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class ConfigTempleRaiding : BaseConfig, IConfigTempleRaiding
{
	[FromCsv("CurrencyCategory")]
	[SerializeField]
	private string currencyCategory; //Field offset: 0x18
	[FromCsv("Currency")]
	[SerializeField]
	private ResourceType currency; //Field offset: 0x20
	[FromCsv("RandomLootPackage")]
	[SerializeField]
	private string randomLootPackage; //Field offset: 0x28
	[FromCsv("RandomLootDropRate")]
	[SerializeField]
	private float randomLootDropRate; //Field offset: 0x30
	[FromCsv("ShopCategory")]
	[SerializeField]
	private string shopCategory; //Field offset: 0x38
	[FromCsv("StartCurrencyValue")]
	[SerializeField]
	private int startCurrencyValue; //Field offset: 0x40
	[FromCsv("CompensationCurrency")]
	[SerializeField]
	private ResourceType compensationCurrency; //Field offset: 0x44
	[FromCsv("CompensationRate")]
	[SerializeField]
	private float compensationRate; //Field offset: 0x48
	[SerializeField]
	private ConfigTempleRaidingStage[] stages; //Field offset: 0x50

	public override ResourceType CompensationCurrency
	{
		 get { } //Length: 8
	}

	public override float CompensationRate
	{
		 get { } //Length: 8
	}

	public override ResourceType Currency
	{
		 get { } //Length: 8
	}

	public override string CurrencyCategory
	{
		 get { } //Length: 8
	}

	public override float RandomLootDropRate
	{
		 get { } //Length: 8
	}

	public override string RandomLootPackage
	{
		 get { } //Length: 8
	}

	public override string ShopCategory
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<IConfigTempleRaidingStage> Stages
	{
		 get { } //Length: 8
	}

	public override int StartCurrencyValue
	{
		 get { } //Length: 8
	}

	public ConfigTempleRaiding() { }

	public override ResourceType get_CompensationCurrency() { }

	public override float get_CompensationRate() { }

	public override ResourceType get_Currency() { }

	public override string get_CurrencyCategory() { }

	public override float get_RandomLootDropRate() { }

	public override string get_RandomLootPackage() { }

	public override string get_ShopCategory() { }

	public override IReadOnlyList<IConfigTempleRaidingStage> get_Stages() { }

	public override int get_StartCurrencyValue() { }

}

