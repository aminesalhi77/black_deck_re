namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class DataLootConfig : IDataLootConfig, ISerializationCallbackReceiver
{
	[SerializeField]
	private int limit; //Field offset: 0x10
	[FromCsv("Loot mode")]
	[SerializeField]
	private LootMode mode; //Field offset: 0x14
	[FromCsv("Parameter A")]
	[SerializeField]
	private string parameterA; //Field offset: 0x18
	[FromCsv("Parameter B")]
	[SerializeField]
	private int parameterB; //Field offset: 0x20
	[FromCsv("Parameter C")]
	[SerializeField]
	private int parameterC; //Field offset: 0x24
	private ObscuredInt _obscuredMode; //Field offset: 0x28
	private ObscuredString _obscuredParameterA; //Field offset: 0x40
	private ObscuredInt _obscuredParameterB; //Field offset: 0x48
	private ObscuredInt _obscuredParameterC; //Field offset: 0x5C
	private ObscuredInt _obscuredLimit; //Field offset: 0x70

	public override int Limit
	{
		 get { } //Length: 48
	}

	[JsonProperty("mode")]
	public override LootMode Mode
	{
		 get { } //Length: 48
	}

	[JsonProperty("A")]
	public override string ParameterA
	{
		 get { } //Length: 12
	}

	[JsonProperty("B")]
	public override int ParameterB
	{
		 get { } //Length: 48
	}

	[JsonProperty("C")]
	public override int ParameterC
	{
		 get { } //Length: 48
	}

	public DataLootConfig() { }

	public DataLootConfig Clone() { }

	internal static DataLootConfig Create(String[] values) { }

	internal static DataLootConfig Create(IReadOnlyList<String> dataString, int startIndex) { }

	internal static List<DataLootConfig> CreateList(IReadOnlyList<String> dataString, int startIndex) { }

	private void EncryptData() { }

	public override int get_Limit() { }

	public override LootMode get_Mode() { }

	public override string get_ParameterA() { }

	public override int get_ParameterB() { }

	public override int get_ParameterC() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

}

