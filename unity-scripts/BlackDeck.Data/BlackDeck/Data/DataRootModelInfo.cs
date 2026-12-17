using System;
using System.Collections.Generic;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataRootModelInfo : DataRootModelBase, IDataModelInfo
{
	[JsonProperty("bn")]
	public Dictionary<int, int> BuildNumber;

	[JsonProperty("AvailableAvatars")]
	public List<ObscuredInt> AvailableAvatars;

	[JsonProperty("AlertsCounter")]
	public Dictionary<AlertType, ObscuredInt> AlertsCounter;

	[JsonProperty("RateStatus")]
	public int RateStatus;

	[JsonProperty("IsShowArenaAlertFreeRefresh")]
	public bool IsShowArenaAlertFreeRefresh;

	[JsonProperty("LastEnvironment")]
	public BackendType LastEnvironment;

	[ProtoMember(7, Name = "BuildNumber")]
	[JsonIgnore]
	public Dictionary<int, int> BuildNumberProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(15, Name = "AvailableAvatars")]
	[JsonIgnore]
	public IList<int> AvailableAvatarsProto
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
	[ProtoMember(16, Name = "AlertsCounter")]
	public IDictionary<int, int> AlertsCounterProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(17, Name = "RateStatus")]
	[JsonIgnore]
	public int RateStatusProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[ProtoMember(18, Name = "IsShowArenaAlertFreeRefresh")]
	[JsonIgnore]
	public bool IsShowArenaAlertFreeRefreshProto
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[ProtoMember(19, Name = "LastEnvironment")]
	[JsonIgnore]
	public int LastEnvironmentProto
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
	int IDataModelInfo.RateStatus => 0;

	[JsonIgnore]
	bool IDataModelInfo.IsShowArenaAlertFreeRefresh => false;

	int IDataModelInfo.GetAlertCounter(AlertType alertType)
	{
		return 0;
	}
}
