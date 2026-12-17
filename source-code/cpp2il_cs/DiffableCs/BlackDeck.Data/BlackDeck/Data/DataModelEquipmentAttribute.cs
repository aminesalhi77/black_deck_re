namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
public class DataModelEquipmentAttribute : DataModelBase, IDataModelEquipmentAttribute
{
	[JsonIgnore]
	internal EquipmentAttributeType Type; //Field offset: 0x10
	[JsonIgnore]
	internal ObscuredFloat Value; //Field offset: 0x14
	[JsonIgnore]
	internal ObscuredInt Level; //Field offset: 0x2C

	[JsonIgnore]
	private override int BlackDeck.IDataModelEquipmentAttribute.Level
	{
		private get { } //Length: 48
	}

	[JsonIgnore]
	private override EquipmentAttributeType BlackDeck.IDataModelEquipmentAttribute.Type
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override float BlackDeck.IDataModelEquipmentAttribute.Value
	{
		private get { } //Length: 160
	}

	[JsonIgnore]
	public override bool IsPercent
	{
		 get { } //Length: 16
	}

	[JsonIgnore]
	public override string NameLoc
	{
		 get { } //Length: 152
	}

	[JsonIgnore]
	public override string NameShortLoc
	{
		 get { } //Length: 176
	}

	public DataModelEquipmentAttribute(IDataModelEquipmentAttribute otherAttribute) { }

	public DataModelEquipmentAttribute(EquipmentAttributeType type, int level, double value) { }

	private override int BlackDeck.IDataModelEquipmentAttribute.get_Level() { }

	private override EquipmentAttributeType BlackDeck.IDataModelEquipmentAttribute.get_Type() { }

	private override float BlackDeck.IDataModelEquipmentAttribute.get_Value() { }

	public override bool get_IsPercent() { }

	public override string get_NameLoc() { }

	public override string get_NameShortLoc() { }

	public void SetValue(float value, string description) { }

	public virtual string ToString() { }

}

