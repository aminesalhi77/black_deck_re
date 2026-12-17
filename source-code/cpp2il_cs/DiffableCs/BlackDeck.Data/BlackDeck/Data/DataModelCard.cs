namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public sealed class DataModelCard : DataModelBase, IDataModelCard
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<Int32, ObscuredInt> <>9__69_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal ObscuredInt <.ctor>b__69_0(int x) { }

	}

	[CompilerGenerated]
	private string <id>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <configId>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private ObscuredInt <foilLevel>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private ObscuredString <fqtn>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private ObscuredBool <isOld>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private ObscuredInt <exp>k__BackingField; //Field offset: 0x4C
	[CompilerGenerated]
	private ObscuredInt <level>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private ObscuredInt <rank>k__BackingField; //Field offset: 0x74
	[CompilerGenerated]
	private ObscuredInt <ascension>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private List<ObscuredInt> <abilities>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private List<DataModelEquipment> <equipments>k__BackingField; //Field offset: 0xA8
	[Nullable(2)]
	private IConfigCard _configCard; //Field offset: 0xB0

	[JsonProperty("abilities")]
	public List<ObscuredInt> abilities
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(10, Name = "abilities", OverwriteList = True)]
	public IList<Int32> abilitiesProto
	{
		 get { } //Length: 72
		 set { } //Length: 680
	}

	[JsonProperty("ascension")]
	public ObscuredInt ascension
	{
		[CompilerGenerated]
		 get { } //Length: 20
		[CompilerGenerated]
		 set { } //Length: 20
	}

	[JsonIgnore]
	[ProtoMember(9, Name = "ascension")]
	public int ascensionProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	[JsonIgnore]
	private override IReadOnlyList<Int32> BlackDeck.IDataModelCard.AbilityLevels
	{
		private get { } //Length: 72
	}

	[JsonIgnore]
	private override int BlackDeck.IDataModelCard.Ascension
	{
		private get { } //Length: 48
	}

	[JsonIgnore]
	private override string BlackDeck.IDataModelCard.ConfigId
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override IReadOnlyList<IDataModelEquipment> BlackDeck.IDataModelCard.Equipments
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override int BlackDeck.IDataModelCard.Exp
	{
		private get { } //Length: 48
	}

	[JsonIgnore]
	private override int BlackDeck.IDataModelCard.FoilLevel
	{
		private get { } //Length: 48
	}

	[JsonIgnore]
	private override string BlackDeck.IDataModelCard.FQTN
	{
		private get { } //Length: 12
	}

	[JsonIgnore]
	private override string BlackDeck.IDataModelCard.Id
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override bool BlackDeck.IDataModelCard.IsOld
	{
		private get { } //Length: 20
	}

	[JsonIgnore]
	private override int BlackDeck.IDataModelCard.Level
	{
		private get { } //Length: 48
	}

	[JsonIgnore]
	private override int BlackDeck.IDataModelCard.Rank
	{
		private get { } //Length: 48
	}

	[JsonIgnore]
	public private override IConfigCard ConfigCard
	{
		 get { } //Length: 628
		private set { } //Length: 8
	}

	[JsonProperty("configId")]
	public string configId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "configId")]
	public string configIdProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonProperty("equipments")]
	public List<DataModelEquipment> equipments
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(11, Name = "equipments")]
	public List<DataModelEquipment> equipmentsProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonProperty("experience")]
	public ObscuredInt exp
	{
		[CompilerGenerated]
		 get { } //Length: 20
		[CompilerGenerated]
		 set { } //Length: 20
	}

	[JsonIgnore]
	[ProtoMember(6, Name = "exp")]
	public int expProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	[JsonProperty("foil")]
	public ObscuredInt foilLevel
	{
		[CompilerGenerated]
		 get { } //Length: 20
		[CompilerGenerated]
		 set { } //Length: 20
	}

	[JsonIgnore]
	[ProtoMember(12, Name = "foilLevel")]
	public int foilLevelProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	[JsonProperty("fqtn")]
	public ObscuredString fqtn
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(4, Name = "fqtn")]
	public string fqtnProto
	{
		 get { } //Length: 12
		 set { } //Length: 40
	}

	[JsonProperty("id")]
	public string id
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "id")]
	public string idProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[Obsolete("[BDM-16238] Since v1.29.5 used property foilLevelProto")]
	[ProtoMember(3, Name = "isFoil")]
	public bool isFoilProtoObsolete
	{
		 get { } //Length: 8
		 set { } //Length: 68
	}

	[JsonProperty("isOld")]
	public ObscuredBool isOld
	{
		[CompilerGenerated]
		 get { } //Length: 16
		[CompilerGenerated]
		 set { } //Length: 12
	}

	[JsonIgnore]
	[ProtoMember(5, Name = "isOld")]
	public bool isOldProto
	{
		 get { } //Length: 20
		 set { } //Length: 36
	}

	[JsonProperty("level")]
	public ObscuredInt level
	{
		[CompilerGenerated]
		 get { } //Length: 20
		[CompilerGenerated]
		 set { } //Length: 20
	}

	[JsonIgnore]
	[ProtoMember(7, Name = "level")]
	public int levelProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	[JsonProperty("rank")]
	public ObscuredInt rank
	{
		[CompilerGenerated]
		 get { } //Length: 20
		[CompilerGenerated]
		 set { } //Length: 20
	}

	[JsonIgnore]
	[ProtoMember(8, Name = "rank")]
	public int rankProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	public DataModelCard(IDataModelCard model) { }

	public DataModelCard(IConfigCard configCard, string configId, string id, bool isSetRank = true) { }

	public DataModelCard(string id, string configId, bool isOld, int exp, int level, int rank, int ascension, string fqtn, int foilLevel, List<ObscuredInt> abilities, List<DataModelEquipment> equipments) { }

	public DataModelCard(string configId, string id, bool isSetRank = true) { }

	public DataModelCard() { }

	private override IReadOnlyList<Int32> BlackDeck.IDataModelCard.get_AbilityLevels() { }

	private override int BlackDeck.IDataModelCard.get_Ascension() { }

	private override string BlackDeck.IDataModelCard.get_ConfigId() { }

	private override IReadOnlyList<IDataModelEquipment> BlackDeck.IDataModelCard.get_Equipments() { }

	private override int BlackDeck.IDataModelCard.get_Exp() { }

	private override int BlackDeck.IDataModelCard.get_FoilLevel() { }

	private override string BlackDeck.IDataModelCard.get_FQTN() { }

	private override string BlackDeck.IDataModelCard.get_Id() { }

	private override bool BlackDeck.IDataModelCard.get_IsOld() { }

	private override int BlackDeck.IDataModelCard.get_Level() { }

	private override int BlackDeck.IDataModelCard.get_Rank() { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	public List<ObscuredInt> get_abilities() { }

	public IList<Int32> get_abilitiesProto() { }

	[CompilerGenerated]
	public ObscuredInt get_ascension() { }

	public int get_ascensionProto() { }

	public override IConfigCard get_ConfigCard() { }

	[CompilerGenerated]
	public string get_configId() { }

	public string get_configIdProto() { }

	[CompilerGenerated]
	public List<DataModelEquipment> get_equipments() { }

	public List<DataModelEquipment> get_equipmentsProto() { }

	[CompilerGenerated]
	public ObscuredInt get_exp() { }

	public int get_expProto() { }

	[CompilerGenerated]
	public ObscuredInt get_foilLevel() { }

	public int get_foilLevelProto() { }

	[CompilerGenerated]
	public ObscuredString get_fqtn() { }

	public string get_fqtnProto() { }

	[CompilerGenerated]
	public string get_id() { }

	public string get_idProto() { }

	public bool get_isFoilProtoObsolete() { }

	[CompilerGenerated]
	public ObscuredBool get_isOld() { }

	public bool get_isOldProto() { }

	[CompilerGenerated]
	public ObscuredInt get_level() { }

	public int get_levelProto() { }

	[CompilerGenerated]
	public ObscuredInt get_rank() { }

	public int get_rankProto() { }

	[CompilerGenerated]
	public void set_abilities(List<ObscuredInt> value) { }

	public void set_abilitiesProto(IList<Int32> value) { }

	[CompilerGenerated]
	public void set_ascension(ObscuredInt value) { }

	public void set_ascensionProto(int value) { }

	private void set_ConfigCard(IConfigCard value) { }

	[CompilerGenerated]
	public void set_configId(string value) { }

	public void set_configIdProto(string value) { }

	[CompilerGenerated]
	public void set_equipments(List<DataModelEquipment> value) { }

	public void set_equipmentsProto(List<DataModelEquipment> value) { }

	[CompilerGenerated]
	public void set_exp(ObscuredInt value) { }

	public void set_expProto(int value) { }

	[CompilerGenerated]
	public void set_foilLevel(ObscuredInt value) { }

	public void set_foilLevelProto(int value) { }

	[CompilerGenerated]
	public void set_fqtn(ObscuredString value) { }

	public void set_fqtnProto(string value) { }

	[CompilerGenerated]
	public void set_id(string value) { }

	public void set_idProto(string value) { }

	public void set_isFoilProtoObsolete(bool value) { }

	[CompilerGenerated]
	public void set_isOld(ObscuredBool value) { }

	public void set_isOldProto(bool value) { }

	[CompilerGenerated]
	public void set_level(ObscuredInt value) { }

	public void set_levelProto(int value) { }

	[CompilerGenerated]
	public void set_rank(ObscuredInt value) { }

	public void set_rankProto(int value) { }

}

