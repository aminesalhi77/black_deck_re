using System;
using System.Collections.Generic;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataModelCard : DataModelBase, IDataModelCard
{
	private IConfigCard? _configCard;

	[JsonIgnore]
	string IDataModelCard.Id => null;

	[JsonIgnore]
	string IDataModelCard.ConfigId => null;

	[JsonIgnore]
	int IDataModelCard.Exp => 0;

	[JsonIgnore]
	int IDataModelCard.Rank => 0;

	[JsonIgnore]
	int IDataModelCard.Level => 0;

	[JsonIgnore]
	int IDataModelCard.Ascension => 0;

	[JsonIgnore]
	IReadOnlyList<int> IDataModelCard.AbilityLevels => null;

	[JsonIgnore]
	IReadOnlyList<IDataModelEquipment> IDataModelCard.Equipments => null;

	[JsonIgnore]
	bool IDataModelCard.IsOld => false;

	[JsonIgnore]
	int IDataModelCard.FoilLevel => 0;

	[JsonIgnore]
	string IDataModelCard.FQTN => null;

	[JsonProperty("id")]
	public string id { get; set; }

	[JsonProperty("configId")]
	public string configId { get; set; }

	[JsonProperty("foil")]
	public ObscuredInt foilLevel { get; set; }

	[JsonProperty("fqtn")]
	public ObscuredString fqtn { get; set; }

	[JsonProperty("isOld")]
	public ObscuredBool isOld { get; set; }

	[JsonProperty("experience")]
	public ObscuredInt exp { get; set; }

	[JsonProperty("level")]
	public ObscuredInt level { get; set; }

	[JsonProperty("rank")]
	public ObscuredInt rank { get; set; }

	[JsonProperty("ascension")]
	public ObscuredInt ascension { get; set; }

	[JsonProperty("abilities")]
	public List<ObscuredInt> abilities { get; set; }

	[JsonProperty("equipments")]
	public List<DataModelEquipment> equipments { get; set; }

	[JsonIgnore]
	public IConfigCard ConfigCard
	{
		get
		{
			return null;
		}
		private set
		{
		}
	}

	[ProtoMember(1, Name = "id")]
	[JsonIgnore]
	public string idProto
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
	[ProtoMember(2, Name = "configId")]
	public string configIdProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(3, Name = "isFoil")]
	[JsonIgnore]
	[Obsolete("[BDM-16238] Since v1.29.5 used property foilLevelProto")]
	public bool isFoilProtoObsolete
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
	[ProtoMember(4, Name = "fqtn")]
	public string fqtnProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(5, Name = "isOld")]
	[JsonIgnore]
	public bool isOldProto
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
	[ProtoMember(6, Name = "exp")]
	public int expProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[ProtoMember(7, Name = "level")]
	[JsonIgnore]
	public int levelProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[ProtoMember(8, Name = "rank")]
	[JsonIgnore]
	public int rankProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[ProtoMember(9, Name = "ascension")]
	[JsonIgnore]
	public int ascensionProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[ProtoMember(10, Name = "abilities", OverwriteList = true)]
	[JsonIgnore]
	public IList<int> abilitiesProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(11, Name = "equipments")]
	[JsonIgnore]
	public List<DataModelEquipment> equipmentsProto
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
	[ProtoMember(12, Name = "foilLevel")]
	public int foilLevelProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public DataModelCard()
	{
	}

	public DataModelCard(string configId, string id, bool isSetRank = true)
	{
	}

	public DataModelCard(IConfigCard configCard, string configId, string id, bool isSetRank = true)
	{
	}

	public DataModelCard(IDataModelCard model)
	{
	}

	public DataModelCard(string id, string configId, bool isOld, int exp, int level, int rank, int ascension, string fqtn, int foilLevel, List<ObscuredInt> abilities, List<DataModelEquipment> equipments)
	{
	}

	public override bool Equals(object? obj)
	{
		return false;
	}
}
