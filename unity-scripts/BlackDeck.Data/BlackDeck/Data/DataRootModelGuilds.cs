using System;
using System.Collections.Generic;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public class DataRootModelGuilds : DataRootModelBase, IDataModelGuilds
{
	[JsonProperty("ifg")]
	internal ObscuredBool isFirstGuild;

	[JsonProperty("gi")]
	internal ObscuredString guildId;

	[JsonProperty("gr")]
	internal GuildRole guildRole;

	[JsonProperty("ilsa")]
	internal ObscuredBool isLegendarySundayActive;

	[JsonProperty("issjp")]
	internal ObscuredBool isShowJoinedPopUp;

	[JsonProperty("isskp")]
	internal ObscuredBool isShowKickedPopUp;

	[JsonProperty("gl")]
	internal ObscuredInt guildLevel;

	[JsonProperty("jgl")]
	internal ObscuredInt joinGuildLevel;

	[JsonProperty("iqna")]
	internal ObscuredBool isQuestsNewAlert;

	[JsonProperty("lr")]
	public Dictionary<int, bool> levelRewards;

	[ProtoMember(1, Name = "isFirstGuild")]
	[JsonIgnore]
	public bool isFirstGuildProto
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[ProtoMember(2, Name = "guildId")]
	[JsonIgnore]
	public string guildIdProto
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
	[ProtoMember(3, Name = "guildRole")]
	public int guildRoleProto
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
	[ProtoMember(4, Name = "isLegendarySundayActive")]
	public bool isLegendarySundayActiveProto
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
	[ProtoMember(5, Name = "isShowJoinedPopUp")]
	public bool isShowJoinedPopUpProto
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
	[ProtoMember(6, Name = "isShowKickedPopUp")]
	public bool isShowKickedPopUpProto
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[ProtoMember(18, Name = "guildLevel")]
	[JsonIgnore]
	public int guildLevelProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[ProtoMember(19, Name = "joinGuildLevel")]
	[JsonIgnore]
	public int joinGuildLevelProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[ProtoMember(22, Name = "isQuestsNewAlert")]
	[JsonIgnore]
	public bool isQuestsNewAlertProto
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[ProtoMember(23, Name = "levelRewards")]
	[JsonIgnore]
	public Dictionary<int, bool> levelRewardsProto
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
	string IDataModelGuilds.GuildId => null;

	[JsonIgnore]
	GuildRole IDataModelGuilds.GuildRole => GuildRole.Leader;

	[JsonIgnore]
	bool IDataModelGuilds.IsLegendarySundayActive => false;

	[JsonIgnore]
	bool IDataModelGuilds.IsShowJoinedPopUp => false;

	[JsonIgnore]
	bool IDataModelGuilds.IsShowKickedPopUp => false;

	[JsonIgnore]
	bool IDataModelGuilds.IsQuestsNewAlert => false;

	[JsonIgnore]
	int IDataModelGuilds.GuildLevel => 0;

	[JsonIgnore]
	int IDataModelGuilds.JoinGuildLevel => 0;

	[JsonIgnore]
	IReadOnlyDictionary<int, bool> IDataModelGuilds.LevelRewards => null;
}
