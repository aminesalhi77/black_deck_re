using System;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public class DataRootModelSettings : DataRootModelBase, IDataModelSettings
{
	[JsonProperty("DontShowSacrificeCard3Stars")]
	public bool DontShowSacrificeCard3Stars;

	[JsonProperty("DontShowSacrificeCardWithEquipments")]
	public bool DontShowSacrificeCardWithEquipments;

	[JsonProperty("DontShowPossibleUseCardInFuse")]
	public bool DontShowPossibleUseCardInFuse;

	[JsonProperty("DontShowSacrificeCardWithFoil")]
	public bool DontShowSacrificeCardWithFoil;

	[JsonProperty("IsUsingFastSacrificeRareCards")]
	public bool IsUsingFastSacrificeRareCards;

	[JsonProperty("IsUsingFastSacrificeEpicCards")]
	public bool IsUsingFastSacrificeEpicCards;

	[JsonProperty("IsPriorityFastSacrificeBrews")]
	public bool IsPriorityFastSacrificeBrews;

	[JsonProperty("DontShowSacrificeCardTrait")]
	public bool DontShowSacrificeCardTrait;

	[JsonProperty("DontShowSacrificeCardSkins")]
	public bool DontShowSacrificeCardSkins;

	[JsonProperty("EquipmentUpgradeOption")]
	public int EquipmentUpgradeOption;

	[ProtoMember(1, Name = "DontShowSacrificeCard3Stars")]
	[JsonIgnore]
	public bool DontShowSacrificeCard3StarsProto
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
	[ProtoMember(2, Name = "DontShowSacrificeCardWithEquipments")]
	public bool DontShowSacrificeCardWithEquipmentsProto
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[ProtoMember(3, Name = "DontShowPossibleUseCardInFuse")]
	[JsonIgnore]
	public bool DontShowPossibleUseCardInFuseProto
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[ProtoMember(4, Name = "DontShowSacrificeCardWithFoil")]
	[JsonIgnore]
	public bool DontShowSacrificeCardWithFoilProto
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[ProtoMember(5, Name = "IsUsingFastSacrificeRareCards")]
	[JsonIgnore]
	public bool IsUsingFastSacrificeRareCardsProto
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[ProtoMember(6, Name = "IsUsingFastSacrificeEpicCards")]
	[JsonIgnore]
	public bool IsUsingFastSacrificeEpicCardsProto
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[ProtoMember(7, Name = "IsPriorityFastSacrificeBrews")]
	[JsonIgnore]
	public bool IsPriorityFastSacrificeBrewsProto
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
	[ProtoMember(8, Name = "DontShowSacrificeCardTrait")]
	public bool DontShowSacrificeCardTraitProto
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[ProtoMember(9, Name = "EquipmentUpgradeOption")]
	[JsonIgnore]
	public int EquipmentUpgradeOptionProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[ProtoMember(10, Name = "DontShowSacrificeCardSkins")]
	[JsonIgnore]
	public bool DontShowSacrificeCardSkinsProto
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
	bool IDataModelSettings.DontShowSacrificeCard3Stars => false;

	[JsonIgnore]
	bool IDataModelSettings.DontShowSacrificeCardWithEquipments => false;

	[JsonIgnore]
	bool IDataModelSettings.DontShowPossibleUseCardInFuse => false;

	[JsonIgnore]
	bool IDataModelSettings.DontShowSacrificeCardWithFoil => false;

	[JsonIgnore]
	bool IDataModelSettings.IsUsingFastSacrificeRareCards => false;

	[JsonIgnore]
	bool IDataModelSettings.IsUsingFastSacrificeEpicCards => false;

	[JsonIgnore]
	bool IDataModelSettings.IsPriorityFastSacrificeBrews => false;

	[JsonIgnore]
	bool IDataModelSettings.DontShowSacrificeCardTrait => false;

	[JsonIgnore]
	bool IDataModelSettings.DontShowSacrificeCardSkins => false;

	[JsonIgnore]
	int IDataModelSettings.EquipmentUpgradeOption => 0;
}
