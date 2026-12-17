using System;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataModelArenaLog : DataModelBase, IDataModelArenaLog
{
	[JsonProperty("Type")]
	internal DataArenaLogType type;

	[JsonProperty("IsWin")]
	internal ObscuredBool isWin;

	[JsonProperty("CupsDelta")]
	internal ObscuredInt cupsDelta;

	[JsonProperty("Enemy")]
	internal DataModelArenaPlayer enemy;

	[JsonProperty("GuildInfo")]
	internal DataModelArenaGuildInfo guildInfo;

	[JsonProperty("Time")]
	internal ObscuredLong time;

	private NetworkGuildInfo? _guildInfo;

	private DataModelArenaGuildInfo? _oldGuildInfo;

	[JsonIgnore]
	bool IDataModelArenaLog.IsWin => false;

	[JsonIgnore]
	DateTime IDataModelArenaLog.Time => default;

	[JsonIgnore]
	DataArenaLogType IDataModelArenaLog.Type => DataArenaLogType.Unknown;

	[JsonIgnore]
	int IDataModelArenaLog.CupsDelta => 0;

	[JsonIgnore]
	IDataModelArenaPlayer IDataModelArenaLog.Enemy => null;

	[JsonIgnore]
	NetworkGuildInfo IDataModelArenaLog.GuildInfo => null;

	[JsonIgnore]
	[ProtoMember(1, Name = "type")]
	public int typeProto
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
	[ProtoMember(2, Name = "isWin")]
	public bool isWinProto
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
	[ProtoMember(3, Name = "cupsDelta")]
	public int cupsDeltaProto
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
	[ProtoMember(4, Name = "enemy")]
	public DataModelArenaPlayer enemyProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(5, Name = "guildInfo")]
	[JsonIgnore]
	public DataModelArenaGuildInfo guildInfoProto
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
	[ProtoMember(6, Name = "time")]
	public long timeProto
	{
		get
		{
			return 0L;
		}
		set
		{
		}
	}

	public override string ToString()
	{
		return null;
	}

	public void UpdateGuildInfo(NetworkGuildInfo newGuildInfo)
	{
	}

	public bool IsEquals(DataModelArenaLog other)
	{
		return false;
	}
}
