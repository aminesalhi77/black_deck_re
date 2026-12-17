namespace BlackDeck.Data.V1192;

[Nullable(0)]
[NullableContext(1)]
public sealed class DataModelCard
{
	[CompilerGenerated]
	private string <id>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <configId>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <fqtn>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private bool <isOld>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private int <exp>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private int <level>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private int <rank>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	private int <ascension>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private int <nftNumber>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	private List<Int32> <abilities>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private List<DataModelEquipment> <equipments>k__BackingField; //Field offset: 0x48

	[JsonProperty("abilities")]
	public private List<Int32> abilities
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonProperty("ascension")]
	public private int ascension
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonProperty("configId")]
	public private string configId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonProperty("equipments")]
	public private List<DataModelEquipment> equipments
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonProperty("experience")]
	public private int exp
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonProperty("fqtn")]
	public private string fqtn
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonProperty("id")]
	public private string id
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonProperty("isOld")]
	public private bool isOld
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	[JsonProperty("level")]
	public private int level
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonProperty("nfuCount")]
	public private int nftNumber
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonProperty("rank")]
	public private int rank
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public DataModelCard(string id, string configId, bool isOld, int exp, int level, int rank, int ascension, string fqtn, int nftNumber, List<Int32> abilities, List<DataModelEquipment> equipments) { }

	internal DataModelCard() { }

	public DataModelCard(string configId, string id) { }

	[CompilerGenerated]
	public List<Int32> get_abilities() { }

	[CompilerGenerated]
	public int get_ascension() { }

	[CompilerGenerated]
	public string get_configId() { }

	[CompilerGenerated]
	public List<DataModelEquipment> get_equipments() { }

	[CompilerGenerated]
	public int get_exp() { }

	[CompilerGenerated]
	public string get_fqtn() { }

	[CompilerGenerated]
	public string get_id() { }

	[CompilerGenerated]
	public bool get_isOld() { }

	[CompilerGenerated]
	public int get_level() { }

	[CompilerGenerated]
	public int get_nftNumber() { }

	[CompilerGenerated]
	public int get_rank() { }

	[CompilerGenerated]
	private void set_abilities(List<Int32> value) { }

	[CompilerGenerated]
	private void set_ascension(int value) { }

	[CompilerGenerated]
	private void set_configId(string value) { }

	[CompilerGenerated]
	private void set_equipments(List<DataModelEquipment> value) { }

	[CompilerGenerated]
	private void set_exp(int value) { }

	[CompilerGenerated]
	private void set_fqtn(string value) { }

	[CompilerGenerated]
	private void set_id(string value) { }

	[CompilerGenerated]
	private void set_isOld(bool value) { }

	[CompilerGenerated]
	private void set_level(int value) { }

	[CompilerGenerated]
	private void set_nftNumber(int value) { }

	[CompilerGenerated]
	private void set_rank(int value) { }

}

