namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ConverterConfig", menuName = "ScriptableObject/Configs/ConverterConfig")]
[Nullable(0)]
[NullableContext(1)]
public class ConverterConfig : BaseConfig, IConfigConverter, IAutoConfigurable, ISerializationCallbackReceiver
{
	[SerializeField]
	private List<Int32> rarityToSunShardsAmounts; //Field offset: 0x18
	[SerializeField]
	private List<Int32> rarityToSunShardsPrices; //Field offset: 0x20
	[SerializeField]
	private List<ConverterItemConfig> items; //Field offset: 0x28
	[SerializeField]
	private ConverterRankRarity[] converterRankRarities; //Field offset: 0x30
	private List<ObscuredInt> _obscuredRarityToSunShardsAmounts; //Field offset: 0x38
	private List<ObscuredInt> _obscuredRarityToSunShardsPrices; //Field offset: 0x40

	public override IReadOnlyList<IConfigConverterItem> Items
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<ObscuredInt> RarityToSunShardsAmounts
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<ObscuredInt> RarityToSunShardsPrices
	{
		 get { } //Length: 8
	}

	public override string ShardFoodCategory
	{
		 get { } //Length: 64
	}

	public ConverterConfig() { }

	public override IReadOnlyList<IConfigConverterItem> get_Items() { }

	public override IReadOnlyList<ObscuredInt> get_RarityToSunShardsAmounts() { }

	public override IReadOnlyList<ObscuredInt> get_RarityToSunShardsPrices() { }

	public override string get_ShardFoodCategory() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	public override void UpdateConfig(bool strict) { }

}

