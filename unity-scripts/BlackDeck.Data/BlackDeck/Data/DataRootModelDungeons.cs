using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataRootModelDungeons : DataRootModelBase, IDataModelDungeons
{
	[JsonProperty("Progress")]
	public Dictionary<string, DataModelProgressDungeon> Progress;

	[JsonProperty("LastDungeonsEpisodeEntered")]
	public int LastDungeonsEpisodeEntered;

	[JsonProperty("LastDungeonsLevelEntered")]
	public int LastDungeonsLevelEntered;

	[JsonProperty("IsAlertDungeonsAllEnergy")]
	public bool IsAlertDungeonsAllEnergy;

	[JsonProperty("IsAlertDungeonsFactionEnergy")]
	public bool IsAlertDungeonsFactionEnergy;

	[ProtoMember(1, Name = "Progress")]
	[JsonIgnore]
	public Dictionary<string, DataModelProgressDungeon> ProgressProto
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
	[ProtoMember(2, Name = "LastDungeonsEpisodeEntered")]
	public int LastDungeonsEpisodeEnteredProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[ProtoMember(3, Name = "LastDungeonsLevelEntered")]
	[JsonIgnore]
	public int LastDungeonsLevelEnteredProto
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
	[ProtoMember(5, Name = "IsAlertDungeonsAllEnergy")]
	public bool IsAlertDungeonsAllEnergyProto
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
	[ProtoMember(6, Name = "IsAlertDungeonsFactionEnergy")]
	public bool IsAlertDungeonsFactionEnergyProto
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
	int IDataModelDungeons.LastDungeonsEpisodeEntered => 0;

	[JsonIgnore]
	int IDataModelDungeons.LastDungeonsLevelEntered => 0;

	[JsonIgnore]
	bool IDataModelDungeons.IsAlertDungeonsAllEnergy => false;

	[JsonIgnore]
	bool IDataModelDungeons.IsAlertDungeonsFactionEnergy => false;

	IDataModelProgressDungeon IDataModelDungeons.GetProgress(string id)
	{
		return null;
	}

	[JsonConstructor]
	public DataRootModelDungeons()
	{
	}

	public DataRootModelDungeons(bool isAlertDungeonsAllEnergy, bool isAlertDungeonsFactionEnergy)
	{
	}
}
