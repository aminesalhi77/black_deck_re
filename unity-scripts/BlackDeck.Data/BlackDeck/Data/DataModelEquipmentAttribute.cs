using System;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;

namespace BlackDeck.Data;

[Serializable]
public class DataModelEquipmentAttribute : DataModelBase, IDataModelEquipmentAttribute
{
	[JsonIgnore]
	internal EquipmentAttributeType Type;

	[JsonIgnore]
	internal ObscuredFloat Value;

	[JsonIgnore]
	internal ObscuredInt Level;

	[JsonIgnore]
	EquipmentAttributeType IDataModelEquipmentAttribute.Type => EquipmentAttributeType.None;

	[JsonIgnore]
	float IDataModelEquipmentAttribute.Value => 0f;

	[JsonIgnore]
	int IDataModelEquipmentAttribute.Level => 0;

	[JsonIgnore]
	public string NameLoc => null;

	[JsonIgnore]
	public string NameShortLoc => null;

	[JsonIgnore]
	public bool IsPercent => false;

	public void SetValue(float value, string description)
	{
	}

	public override string ToString()
	{
		return null;
	}

	public DataModelEquipmentAttribute(IDataModelEquipmentAttribute otherAttribute)
	{
	}

	public DataModelEquipmentAttribute(EquipmentAttributeType type, int level, double value)
	{
	}
}
