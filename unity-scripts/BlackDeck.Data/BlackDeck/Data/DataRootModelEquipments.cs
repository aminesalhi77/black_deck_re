using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataRootModelEquipments : DataRootModelBase
{
	[JsonProperty("Equipments")]
	public List<DataModelEquipment> Equipments;

	[JsonProperty("EquipmentsLevelUpIndexes")]
	internal DataModelIndexEquipmentLevelUp EquipmentsLevelUpIndexes;

	[JsonIgnore]
	[ProtoMember(1, Name = "Equipments")]
	public List<DataModelEquipment> EquipmentsProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "EquipmentsLevelUpIndexes")]
	public DataModelIndexEquipmentLevelUp EquipmentsLevelUpIndexesProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}
}
