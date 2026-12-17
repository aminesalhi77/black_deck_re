using System;
using System.Collections.Generic;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using ProtoBuf;
using UnityEngine;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public class DataModelEquipment : DataModelBase, IDataModelEquipment
{
	[JsonProperty("i")]
	public string SetId;

	[JsonProperty("s")]
	public EquipmentSlot Slot;

	[JsonProperty("r")]
	public EquipmentRarity Rarity;

	[JsonProperty("ra")]
	public ObscuredInt Rank;

	[JsonProperty("l")]
	public ObscuredInt Level;

	[JsonProperty("o")]
	public bool IsOld;

	[JsonProperty("a")]
	public ObscuredString IdAttributeConfig;

	[JsonProperty("t")]
	public List<EquipmentAttributeType> AttributeTypes;

	[JsonProperty("id")]
	public ObscuredULong Id;

	private IConfigEquipmentElement? _equipmentElementConfig;

	private IConfigSetEquipment? _setConfig;

	private List<DataModelEquipmentAttribute>? _attributes;

	private bool _multiSelectAttributes;

	private bool _randomSecondaryAttributes;

	[JsonIgnore]
	ulong IDataModelEquipment.Id => 0uL;

	[JsonIgnore]
	EquipmentSlot IDataModelEquipment.EquipmentSlot => EquipmentSlot.None;

	[JsonIgnore]
	EquipmentRarity IDataModelEquipment.Rarity => EquipmentRarity.None;

	[JsonIgnore]
	int IDataModelEquipment.Rank => 0;

	[JsonIgnore]
	int IDataModelEquipment.Level => 0;

	[JsonIgnore]
	bool IDataModelEquipment.IsOld => false;

	[JsonIgnore]
	string IDataModelEquipment.IdAttributeConfig => null;

	[JsonIgnore]
	IReadOnlyList<IDataModelEquipmentAttribute> IDataModelEquipment.Attributes => null;

	[JsonIgnore]
	string IDataModelEquipment.SetId => null;

	[JsonIgnore]
	ConfigEnums.FractionType IDataModelEquipment.FractionType => ConfigEnums.FractionType.None;

	[JsonIgnore]
	string IDataModelEquipment.IconName => null;

	[JsonIgnore]
	string IDataModelEquipment.NameKey => null;

	[JsonIgnore]
	string IDataModelEquipment.SetIcon => null;

	[JsonIgnore]
	Color IDataModelEquipment.SetIconColor => default;

	[JsonIgnore]
	string IDataModelEquipment.SetNameLocKey => null;

	[JsonIgnore]
	string IDataModelEquipment.SetDescriptionLocKey => null;

	[JsonIgnore]
	int IDataModelEquipment.SetCountToBonus => 0;

	[JsonIgnore]
	public IReadOnlyList<DataModelEquipmentAttribute> Attributes => null;

	[JsonIgnore]
	public IConfigEquipmentElement EquipmentElementConfig => null;

	[JsonIgnore]
	public IConfigSetEquipment SetConfig => null;

	[JsonIgnore]
	public bool MultiSelectAttributes
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[JsonIgnore]
	public bool RandomSecondaryAttributes
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[JsonIgnore]
	public EquipmentViewEnum EquipmentView { get; private set; }

	[JsonIgnore]
	[ProtoMember(1, Name = "SetId")]
	public string SetIdProto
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
	[ProtoMember(2, Name = "Slot")]
	public int SlotProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[ProtoMember(3, Name = "Rarity")]
	[JsonIgnore]
	public int RarityProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[JsonIgnore]
	[ProtoMember(4, Name = "Rank")]
	public int RankProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[JsonIgnore]
	[ProtoMember(5, Name = "Level")]
	public int LevelProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[ProtoMember(6, Name = "IsOld")]
	[JsonIgnore]
	public bool IsOldProto
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[JsonIgnore]
	[ProtoMember(7, Name = "IdAttributeConfig")]
	public string IdAttributeConfigProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(8, Name = "AttributeTypes")]
	[JsonIgnore]
	public IList<int> AttributeTypesProto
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
	[ProtoMember(9, Name = "Id")]
	public ulong IdProto
	{
		get
		{
			return 0uL;
		}
		set
		{
		}
	}

	float IDataModelEquipment.GetScore(IDeckCard card)
	{
		return 0f;
	}

	public void SetupId(ulong id)
	{
	}

	public float GetScore(IDeckCard card)
	{
		return 0f;
	}

	public void FindConfig()
	{
	}

	[JsonConstructor]
	public DataModelEquipment()
	{
	}

	public DataModelEquipment(IDataModelEquipment otherEquipment, bool copyAttributes)
	{
	}

	public DataModelEquipment(string setId, EquipmentSlot slot, EquipmentRarity rarity, int rank, int level, List<(EquipmentAttributeType type, int level, float value)> attributes, string idAttributeConfig)
	{
	}

	public DataModelEquipment(string setId, EquipmentSlot slot, EquipmentRarity rarity, int rank, int level, List<EquipmentAttributeType> attributeTypes, string attributesConfigId, bool isOld)
	{
	}

	public DataModelEquipment(ulong id, string setId, EquipmentSlot slot, EquipmentRarity rarity, int rank, int level, List<EquipmentAttributeType> attributeTypes, string attributesConfigId, bool isOld)
	{
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public bool IsSame(object obj)
	{
		return false;
	}

	public bool IsAttackTypes(out ConfigEnums.AttackTypes attackTypes)
	{
		attackTypes = default;
		return false;
	}

	public bool IsFractionType(out ConfigEnums.FractionType fractionType)
	{
		fractionType = default;
		return false;
	}

	public bool IsValid()
	{
		return false;
	}

	public override string ToString()
	{
		return null;
	}
}
