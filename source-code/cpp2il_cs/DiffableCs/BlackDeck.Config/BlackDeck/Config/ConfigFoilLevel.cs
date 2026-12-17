namespace BlackDeck.Config;

public class ConfigFoilLevel : IConfigFoilLevel, ISerializationCallbackReceiver
{
	[FromCsv("FoilLevel")]
	[SerializeField]
	internal int foilLevel; //Field offset: 0x10
	[FromCsv("LegendaryPriceEssence")]
	[SerializeField]
	[Space]
	internal int legendaryPriceEssence; //Field offset: 0x14
	[FromCsv("EpicPriceEssence")]
	[SerializeField]
	internal int epicPriceEssence; //Field offset: 0x18
	[FromCsv("RarePriceEssence")]
	[SerializeField]
	internal int rarePriceEssence; //Field offset: 0x1C
	[FromCsv("Power")]
	[SerializeField]
	[Space]
	internal float power; //Field offset: 0x20
	[FromCsv("CritChance")]
	[SerializeField]
	internal float criticalChance; //Field offset: 0x24
	[FromCsv("CritDamage")]
	[SerializeField]
	internal float criticalDamage; //Field offset: 0x28
	private ObscuredInt _obscuredLegendaryPriceEssence; //Field offset: 0x2C
	private ObscuredInt _obscuredEpicPriceEssence; //Field offset: 0x40
	private ObscuredInt _obscuredRarePriceEssence; //Field offset: 0x54

	public override float CriticalChance
	{
		 get { } //Length: 8
	}

	public override float CriticalDamage
	{
		 get { } //Length: 8
	}

	public override int FoilLevel
	{
		 get { } //Length: 8
	}

	public override float Power
	{
		 get { } //Length: 8
	}

	public ConfigFoilLevel() { }

	public override float get_CriticalChance() { }

	public override float get_CriticalDamage() { }

	public override int get_FoilLevel() { }

	public override float get_Power() { }

	public override int GetFoilLevelPrice(RarityType rarityType) { }

	public bool IsValid() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

}

