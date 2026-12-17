using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class ConfigGuildBossReward : IConfigGuildBossReward
{
	[FromCsv("$GuildBossType")]
	[SerializeField]
	[HideInInspector]
	internal ConfigEnums.GuildBossType guildBossType;

	[SerializeField]
	[FromCsv("GuildBossDifficulty")]
	[HideInInspector]
	internal ConfigEnums.GuildBossDifficulty guildBossDifficulty;

	[SerializeField]
	[FromCsv("ScoreMin")]
	internal int scoreMin;

	[FromCsv("ChestMin")]
	[SerializeField]
	private string chestMin;

	[FromCsv("ScoreNormal")]
	[SerializeField]
	internal int scoreNormal;

	[FromCsv("ChestNormal")]
	[SerializeField]
	internal string chestNormal;

	[SerializeField]
	[FromCsv("ScoreGood")]
	internal int scoreGood;

	[SerializeField]
	[FromCsv("ChestGood")]
	internal string chestGood;

	[SerializeField]
	[FromCsv("ScoreMax")]
	internal int scoreMax;

	[SerializeField]
	[FromCsv("ChestMax")]
	internal string chestMax;

	public int ScoreMin => 0;

	public string ChestMin => null;

	public int ScoreNormal => 0;

	public string ChestNormal => null;

	public int ScoreGood => 0;

	public string ChestGood => null;

	public int ScoreMax => 0;

	public string ChestMax => null;

	public IReadOnlyList<int> Scores => null;

	public IReadOnlyList<string> Chests => null;

	public string GetChest(long score)
	{
		return null;
	}
}
