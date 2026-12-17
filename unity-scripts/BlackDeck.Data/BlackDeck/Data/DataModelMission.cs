using System;
using System.Collections.Generic;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataModelMission : DataModelBase, IDataModelMission
{
	private IConfigMission? _cachedConfig;

	private IDataModelMission? _cachedPrevMission;

	private IDataModelMission? _cachedBlockerMission;

	private IReadOnlyList<IDataModelItem>? _cachedReward;

	private bool _cachedIsAvailable;

	[JsonIgnore]
	private string id;

	[JsonIgnore]
	string IDataModelMission.Id => null;

	[JsonIgnore]
	int IDataModelMission.Tier => 0;

	[JsonIgnore]
	MissionTrigger IDataModelMission.Trigger => MissionTrigger.Unknown;

	[JsonIgnore]
	IConfigMission IDataModelMission.Config => null;

	[JsonIgnore]
	bool IDataModelMission.IsAvailable => false;

	[JsonIgnore]
	bool IDataModelMission.IsComplete => false;

	[JsonIgnore]
	int IDataModelMission.ValueCurrent => 0;

	[JsonIgnore]
	int IDataModelMission.TargetValue => 0;

	[JsonIgnore]
	IDataModelMission? IDataModelMission.PrevMission => null;

	[JsonIgnore]
	public string Id => null;

	[JsonProperty("i")]
	public int Index { get; internal set; }

	[JsonProperty("c")]
	public ObscuredBool Collected { get; internal set; }

	[JsonProperty("v")]
	public ObscuredInt ValueCurrent { get; internal set; }

	[JsonIgnore]
	public IConfigMission Config => null;

	[JsonIgnore]
	internal bool IsAvailable => false;

	[JsonIgnore]
	public DataTypes.MissionType Type => DataTypes.MissionType.Unknown;

	[JsonIgnore]
	public bool IsCollected => false;

	[JsonIgnore]
	internal bool IsComplete => false;

	[JsonIgnore]
	public bool IsLocked => false;

	[JsonIgnore]
	public IDataModelMission? BlockerMission => null;

	[JsonIgnore]
	[ProtoMember(1, Name = "Index")]
	public int IndexProto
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
	[ProtoMember(2, Name = "Collected")]
	public bool CollectedProto
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[ProtoMember(3, Name = "ValueCurrent")]
	[JsonIgnore]
	public int ValueCurrentProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public IReadOnlyList<IDataModelItem> GetReward(IGameRandom random)
	{
		return null;
	}

	public void CheckIsAvailable(IDataRootModelMissions missions)
	{
	}

	public void ClearRewardCache()
	{
	}

	public void ReloadConfig()
	{
	}

	private bool GetIsAvailable(IDataRootModelMissions missions)
	{
		return false;
	}

	[JsonConstructor]
	public DataModelMission()
	{
	}

	public DataModelMission(int index, bool collected, int value)
	{
	}

	internal bool GetIsLocked(int playerRank)
	{
		return false;
	}

	public override bool Equals(object obj)
	{
		return false;
	}
}
