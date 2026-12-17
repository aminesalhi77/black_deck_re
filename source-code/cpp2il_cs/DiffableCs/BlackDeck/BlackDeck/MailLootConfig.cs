namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class MailLootConfig : IDataLootConfig, ISerializationCallbackReceiver
{
	[JsonProperty("IsLimit")]
	public int limit; //Field offset: 0x10
	[JsonProperty("mode")]
	public LootMode mode; //Field offset: 0x14
	[JsonProperty("A")]
	public string parameterA; //Field offset: 0x18
	[JsonProperty("B")]
	public int parameterB; //Field offset: 0x20
	[JsonProperty("C")]
	public int parameterC; //Field offset: 0x24
	private ObscuredInt _obscuredLimit; //Field offset: 0x28
	private ObscuredInt _obscuredMode; //Field offset: 0x3C
	private ObscuredString _obscuredParameterA; //Field offset: 0x50
	private ObscuredInt _obscuredParameterB; //Field offset: 0x58
	private ObscuredInt _obscuredParameterC; //Field offset: 0x6C

	[JsonIgnore]
	public override int Limit
	{
		 get { } //Length: 48
	}

	[JsonIgnore]
	public override LootMode Mode
	{
		 get { } //Length: 48
	}

	[JsonIgnore]
	public override string ParameterA
	{
		 get { } //Length: 12
	}

	[JsonIgnore]
	public override int ParameterB
	{
		 get { } //Length: 48
	}

	[JsonIgnore]
	public override int ParameterC
	{
		 get { } //Length: 48
	}

	public MailLootConfig() { }

	public override int get_Limit() { }

	public override LootMode get_Mode() { }

	public override string get_ParameterA() { }

	public override int get_ParameterB() { }

	public override int get_ParameterC() { }

	public override void OnAfterDeserialize() { }

	[OnDeserialized]
	internal void OnAfterDeserialize(StreamingContext context) { }

	public override void OnBeforeSerialize() { }

}

