using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "AIConfig", menuName = "ScriptableObject/Configs/AIConfig", order = 0)]
internal class AIConfig : BaseConfig, IConfigAI
{
	[Header("Campaign")]
	[SerializeField]
	private DataAI botCampaign;

	[SerializeField]
	private DataAI playerCampaign;

	[SerializeField]
	[Header("Dungeon")]
	private List<AIDungeonConfig> dungeons;

	[SerializeField]
	[Header("Tower")]
	private DataAI botTower;

	[SerializeField]
	private DataAI playerTower;

	[Header("PVP")]
	[SerializeField]
	private DataAI botPVP;

	[SerializeField]
	private DataAI playerPVP;

	[Header("GuildBoss")]
	[SerializeField]
	private DataAI botGuildBoss;

	[SerializeField]
	private DataAI playerGuildBoss;

	[Header("GuildWar")]
	[SerializeField]
	private DataAI botGuildWar;

	[SerializeField]
	private DataAI playerGuildWar;

	public IDataAI GetDataAI(ConfigEnums.GameMode mode, bool isBot, string dungeonId = "")
	{
		return null;
	}

	public IDataAI CreateDataAI(ConfigEnums.AIMode mode, float difficulty, float perfectChance, float errorChance)
	{
		return null;
	}
}
