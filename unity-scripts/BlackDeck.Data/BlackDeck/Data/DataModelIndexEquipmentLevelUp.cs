using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataModelIndexEquipmentLevelUp : DataModelBase
{
	[JsonProperty("i")]
	public List<DataModelIndexEquipmentLevelUpLevel> indexes { get; private set; }

	[ProtoMember(1, Name = "indexes")]
	[JsonIgnore]
	public List<DataModelIndexEquipmentLevelUpLevel> indexesProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[JsonConstructor]
	public DataModelIndexEquipmentLevelUp()
	{
	}

	public DataModelIndexEquipmentLevelUp(List<DataModelIndexEquipmentLevelUpLevel> indexes)
	{
	}

	public int Get(IDataModelEquipment equipment)
	{
		return 0;
	}

	public void Set(IDataModelEquipment equipment, int value)
	{
	}
}
