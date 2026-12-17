namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public class DataModelEquipment : DataModelBase, IDataModelEquipment
{
	[JsonProperty("i")]
	public string SetId; //Field offset: 0x10
	[JsonProperty("s")]
	public EquipmentSlot Slot; //Field offset: 0x18
	[JsonProperty("r")]
	public EquipmentRarity Rarity; //Field offset: 0x1C
	[JsonProperty("ra")]
	public ObscuredInt Rank; //Field offset: 0x20
	[JsonProperty("l")]
	public ObscuredInt Level; //Field offset: 0x34
	[JsonProperty("o")]
	public bool IsOld; //Field offset: 0x48
	[JsonProperty("a")]
	public ObscuredString IdAttributeConfig; //Field offset: 0x50
	[JsonProperty("t")]
	public List<EquipmentAttributeType> AttributeTypes; //Field offset: 0x58
	[JsonProperty("id")]
	public ObscuredULong Id; //Field offset: 0x60
	[Nullable(2)]
	private IConfigEquipmentElement _equipmentElementConfig; //Field offset: 0x88
	[Nullable(2)]
	private IConfigSetEquipment _setConfig; //Field offset: 0x90
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private List<DataModelEquipmentAttribute> _attributes; //Field offset: 0x98
	private bool _multiSelectAttributes; //Field offset: 0xA0
	private bool _randomSecondaryAttributes; //Field offset: 0xA1
	[CompilerGenerated]
	private EquipmentViewEnum <EquipmentView>k__BackingField; //Field offset: 0xA4

	[JsonIgnore]
	public IReadOnlyList<DataModelEquipmentAttribute> Attributes
	{
		 get { } //Length: 964
	}

	[JsonIgnore]
	[ProtoMember(8, Name = "AttributeTypes")]
	public IList<Int32> AttributeTypesProto
	{
		 get { } //Length: 72
		 set { } //Length: 180
	}

	[JsonIgnore]
	private override IReadOnlyList<IDataModelEquipmentAttribute> BlackDeck.IDataModelEquipment.Attributes
	{
		private get { } //Length: 4
	}

	[JsonIgnore]
	private override EquipmentSlot BlackDeck.IDataModelEquipment.EquipmentSlot
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override FractionType BlackDeck.IDataModelEquipment.FractionType
	{
		private get { } //Length: 172
	}

	[JsonIgnore]
	private override string BlackDeck.IDataModelEquipment.IconName
	{
		private get { } //Length: 172
	}

	[JsonIgnore]
	private override ulong BlackDeck.IDataModelEquipment.Id
	{
		private get { } //Length: 48
	}

	[JsonIgnore]
	private override string BlackDeck.IDataModelEquipment.IdAttributeConfig
	{
		private get { } //Length: 12
	}

	[JsonIgnore]
	private override bool BlackDeck.IDataModelEquipment.IsOld
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override int BlackDeck.IDataModelEquipment.Level
	{
		private get { } //Length: 48
	}

	[JsonIgnore]
	private override string BlackDeck.IDataModelEquipment.NameKey
	{
		private get { } //Length: 172
	}

	[JsonIgnore]
	private override int BlackDeck.IDataModelEquipment.Rank
	{
		private get { } //Length: 48
	}

	[JsonIgnore]
	private override EquipmentRarity BlackDeck.IDataModelEquipment.Rarity
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override int BlackDeck.IDataModelEquipment.SetCountToBonus
	{
		private get { } //Length: 172
	}

	[JsonIgnore]
	private override string BlackDeck.IDataModelEquipment.SetDescriptionLocKey
	{
		private get { } //Length: 172
	}

	[JsonIgnore]
	private override string BlackDeck.IDataModelEquipment.SetIcon
	{
		private get { } //Length: 172
	}

	[JsonIgnore]
	private override Color BlackDeck.IDataModelEquipment.SetIconColor
	{
		private get { } //Length: 172
	}

	[JsonIgnore]
	private override string BlackDeck.IDataModelEquipment.SetId
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override string BlackDeck.IDataModelEquipment.SetNameLocKey
	{
		private get { } //Length: 172
	}

	[JsonIgnore]
	public override IConfigEquipmentElement EquipmentElementConfig
	{
		 get { } //Length: 172
	}

	[JsonIgnore]
	public private override EquipmentViewEnum EquipmentView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(7, Name = "IdAttributeConfig")]
	public string IdAttributeConfigProto
	{
		 get { } //Length: 12
		 set { } //Length: 40
	}

	[JsonIgnore]
	[ProtoMember(9, Name = "Id")]
	public ulong IdProto
	{
		 get { } //Length: 48
		 set { } //Length: 68
	}

	[JsonIgnore]
	[ProtoMember(6, Name = "IsOld")]
	public bool IsOldProto
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	[JsonIgnore]
	[ProtoMember(5, Name = "Level")]
	public int LevelProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	[JsonIgnore]
	public override bool MultiSelectAttributes
	{
		 get { } //Length: 8
		 set { } //Length: 24
	}

	[JsonIgnore]
	public override bool RandomSecondaryAttributes
	{
		 get { } //Length: 8
		 set { } //Length: 884
	}

	[JsonIgnore]
	[ProtoMember(4, Name = "Rank")]
	public int RankProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	[JsonIgnore]
	[ProtoMember(3, Name = "Rarity")]
	public int RarityProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	public override IConfigSetEquipment SetConfig
	{
		 get { } //Length: 172
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "SetId")]
	public string SetIdProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "Slot")]
	public int SlotProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonConstructor]
	public DataModelEquipment() { }

	public DataModelEquipment(string setId, EquipmentSlot slot, EquipmentRarity rarity, int rank, int level, List<ValueTuple`3<EquipmentAttributeType, Int32, Single>> attributes, string idAttributeConfig) { }

	public DataModelEquipment(string setId, EquipmentSlot slot, EquipmentRarity rarity, int rank, int level, List<EquipmentAttributeType> attributeTypes, string attributesConfigId, bool isOld) { }

	public DataModelEquipment(ulong id, string setId, EquipmentSlot slot, EquipmentRarity rarity, int rank, int level, List<EquipmentAttributeType> attributeTypes, string attributesConfigId, bool isOld) { }

	public DataModelEquipment(IDataModelEquipment otherEquipment, bool copyAttributes) { }

	private override IReadOnlyList<IDataModelEquipmentAttribute> BlackDeck.IDataModelEquipment.get_Attributes() { }

	private override EquipmentSlot BlackDeck.IDataModelEquipment.get_EquipmentSlot() { }

	private override FractionType BlackDeck.IDataModelEquipment.get_FractionType() { }

	private override string BlackDeck.IDataModelEquipment.get_IconName() { }

	private override ulong BlackDeck.IDataModelEquipment.get_Id() { }

	private override string BlackDeck.IDataModelEquipment.get_IdAttributeConfig() { }

	private override bool BlackDeck.IDataModelEquipment.get_IsOld() { }

	private override int BlackDeck.IDataModelEquipment.get_Level() { }

	private override string BlackDeck.IDataModelEquipment.get_NameKey() { }

	private override int BlackDeck.IDataModelEquipment.get_Rank() { }

	private override EquipmentRarity BlackDeck.IDataModelEquipment.get_Rarity() { }

	private override int BlackDeck.IDataModelEquipment.get_SetCountToBonus() { }

	private override string BlackDeck.IDataModelEquipment.get_SetDescriptionLocKey() { }

	private override string BlackDeck.IDataModelEquipment.get_SetIcon() { }

	private override Color BlackDeck.IDataModelEquipment.get_SetIconColor() { }

	private override string BlackDeck.IDataModelEquipment.get_SetId() { }

	private override string BlackDeck.IDataModelEquipment.get_SetNameLocKey() { }

	private override float BlackDeck.IDataModelEquipment.GetScore(IDeckCard card) { }

	public virtual bool Equals(object obj) { }

	public void FindConfig() { }

	public IReadOnlyList<DataModelEquipmentAttribute> get_Attributes() { }

	public IList<Int32> get_AttributeTypesProto() { }

	public override IConfigEquipmentElement get_EquipmentElementConfig() { }

	[CompilerGenerated]
	public override EquipmentViewEnum get_EquipmentView() { }

	public string get_IdAttributeConfigProto() { }

	public ulong get_IdProto() { }

	public bool get_IsOldProto() { }

	public int get_LevelProto() { }

	public override bool get_MultiSelectAttributes() { }

	public override bool get_RandomSecondaryAttributes() { }

	public int get_RankProto() { }

	public int get_RarityProto() { }

	public override IConfigSetEquipment get_SetConfig() { }

	public string get_SetIdProto() { }

	public int get_SlotProto() { }

	public float GetScore(IDeckCard card) { }

	public override bool IsAttackTypes(out AttackTypes attackTypes) { }

	public override bool IsFractionType(out FractionType fractionType) { }

	public override bool IsSame(object obj) { }

	public bool IsValid() { }

	public void set_AttributeTypesProto(IList<Int32> value) { }

	[CompilerGenerated]
	private void set_EquipmentView(EquipmentViewEnum value) { }

	public void set_IdAttributeConfigProto(string value) { }

	public void set_IdProto(ulong value) { }

	public void set_IsOldProto(bool value) { }

	public void set_LevelProto(int value) { }

	public override void set_MultiSelectAttributes(bool value) { }

	public override void set_RandomSecondaryAttributes(bool value) { }

	public void set_RankProto(int value) { }

	public void set_RarityProto(int value) { }

	public void set_SetIdProto(string value) { }

	public void set_SlotProto(int value) { }

	public void SetupId(ulong id) { }

	public virtual string ToString() { }

}

