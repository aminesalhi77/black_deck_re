using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ConfigGuildBoss", menuName = "ScriptableObject/Guilds/GuildBoss/ConfigGuildBoss", order = 104)]
public class ConfigGuildBoss : BaseConfig, IConfigGuildBoss
{
	[SerializeField]
	internal ConfigEnums.GuildBossType bossType;

	[SerializeField]
	internal string bigIcon;

	[SerializeField]
	internal string banner;

	[SerializeField]
	internal string back;

	[SerializeField]
	internal List<ConfigGuildBossDifficulty> difficulties;

	[SerializeField]
	internal SerializableDateTimeUtc startTime;

	[SerializeField]
	internal int activeMinutes;

	[SerializeField]
	internal int disableMinutes;

	private Dictionary<ConfigEnums.GuildBossDifficulty, ConfigGuildBossDifficulty> _difficultiesCache;

	public ConfigGuildBossDifficulty GuildBoss => null;

	public ConfigEnums.GuildBossType BossType => ConfigEnums.GuildBossType.None;

	public string BigIcon => null;

	public string Banner => null;

	public string Back => null;

	public IReadOnlyList<IConfigGuildBossDifficulty> Difficulties => null;

	public DateTime StartTime => default;

	public int ActiveMinutes => 0;

	public int DisableMinutes => 0;

	public string NameLocKey => null;

	public string DescriptionLocKey => null;

	public IConfigGuildBossDifficulty? GetGuildBossDifficulty(ConfigEnums.GuildBossDifficulty guildBossDifficulty)
	{
		return null;
	}
}
