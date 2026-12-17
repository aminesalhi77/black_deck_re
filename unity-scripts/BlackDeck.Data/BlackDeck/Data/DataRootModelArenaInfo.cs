using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public class DataRootModelArenaInfo : DataRootModelBase, IDataModelArenaInfo
{
	[JsonProperty("Logs")]
	public List<DataModelArenaLog> logs;

	[JsonProperty("Enemies")]
	public List<DataModelArenaPlayer> enemies;

	[JsonProperty("AlertCount")]
	public int alertCount;

	[ProtoMember(1, Name = "logs")]
	[JsonIgnore]
	public List<DataModelArenaLog> logsProto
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
	[ProtoMember(2, Name = "enemies")]
	public List<DataModelArenaPlayer> enemiesProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(3, Name = "alertCount")]
	[JsonIgnore]
	public int alertCountProto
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
	IReadOnlyList<IDataModelArenaPlayer> IDataModelArenaInfo.Enemies => null;

	[JsonIgnore]
	IReadOnlyList<IDataModelArenaLog> IDataModelArenaInfo.Logs => null;

	public void UpdateLogGuildInfo(string playerId, NetworkGuildInfo guildInfo)
	{
	}

	public bool IsLogContains(DataModelArenaLog log)
	{
		return false;
	}

	public void AddLog(DataModelArenaLog logAdd, Dictionary<string, NetworkGuildInfo> guildsInfo)
	{
	}

	public void RemoveLogs(Func<IDataModelArenaLog, bool> predicate)
	{
	}

	public void RemoveLogsAll(Predicate<IDataModelArenaLog> predicate)
	{
	}
}
