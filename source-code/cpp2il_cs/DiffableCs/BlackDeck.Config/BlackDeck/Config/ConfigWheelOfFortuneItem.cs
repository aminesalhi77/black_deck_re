namespace BlackDeck.Config;

public class ConfigWheelOfFortuneItem : IConfigWheelOfFortuneItem, IDataLootConfig, ISerializationCallbackReceiver
{
	[FromCsv("Loot mode")]
	[SerializeField]
	private LootMode mode; //Field offset: 0x10
	[FromCsv("Parameter A")]
	[Nullable(1)]
	[SerializeField]
	private string parameterA; //Field offset: 0x18
	[FromCsv("Parameter B")]
	[SerializeField]
	private int parameterB; //Field offset: 0x20
	[FromCsv("Parameter C")]
	[SerializeField]
	private int parameterC; //Field offset: 0x24
	[FromCsv("Weight")]
	[SerializeField]
	private int weight; //Field offset: 0x28
	private ObscuredInt _obscuredMode; //Field offset: 0x2C
	[Nullable(1)]
	private ObscuredString _obscuredParameterA; //Field offset: 0x40
	private ObscuredInt _obscuredParameterB; //Field offset: 0x48
	private ObscuredInt _obscuredParameterC; //Field offset: 0x5C
	private ObscuredInt _obscuredWeight; //Field offset: 0x70

	public override int Limit
	{
		 get { } //Length: 8
	}

	public override LootMode Mode
	{
		 get { } //Length: 48
	}

	[Nullable(1)]
	public override string ParameterA
	{
		[NullableContext(1)]
		 get { } //Length: 12
	}

	public override int ParameterB
	{
		 get { } //Length: 48
	}

	public override int ParameterC
	{
		 get { } //Length: 48
	}

	public int Quantity
	{
		 get { } //Length: 48
	}

	public override int Weight
	{
		 get { } //Length: 48
	}

	public ConfigWheelOfFortuneItem() { }

	public override int get_Limit() { }

	public override LootMode get_Mode() { }

	[NullableContext(1)]
	public override string get_ParameterA() { }

	public override int get_ParameterB() { }

	public override int get_ParameterC() { }

	public int get_Quantity() { }

	public override int get_Weight() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

}

