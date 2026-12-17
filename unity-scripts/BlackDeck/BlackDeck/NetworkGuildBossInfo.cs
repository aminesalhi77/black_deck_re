using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkGuildBossInfo
{
	[JsonProperty("Type")]
	private int type;

	[JsonProperty("Revision")]
	private int revision;

	[JsonProperty("OpenDifficulty")]
	private int openDifficulty;

	[JsonProperty("Difficulties")]
	private List<NetworkGuildBossDifficulty> difficulties;

	[JsonIgnore]
	public ConfigEnums.GuildBossType Type => ConfigEnums.GuildBossType.None;

	[JsonIgnore]
	public int Revision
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
	public ConfigEnums.GuildBossDifficulty OpenDifficulty
	{
		get
		{
			return ConfigEnums.GuildBossDifficulty.None;
		}
		set
		{
		}
	}

	[JsonIgnore]
	public List<NetworkGuildBossDifficulty> Difficulties => null;
}
