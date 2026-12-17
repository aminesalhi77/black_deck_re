using System.Collections.Generic;

namespace BlackDeck.UI;

public class VictoryDefeatWindowData : GuildBossDifficultyWindowData
{
	public int CupsDelta;

	public bool IsVictory { get; protected set; }

	public IReadOnlyList<IDataModelItem> Items { get; }

	public Dictionary<string, ICardLevelProgress> CardProgresses { get; protected set; }

	public int CardsCount { get; }

	public IConfigCampaignStage StageData { get; }

	public long Damage { get; }

	public long UserDamage { get; }

	public bool IsKilled { get; }

	public VictoryDefeatWindowData()
	{
	}

	public VictoryDefeatWindowData(bool isVictory, IReadOnlyList<IDataModelItem> items, Dictionary<string, ICardLevelProgress> cardProgresses)
	{
	}

	public VictoryDefeatWindowData(bool isVictory, IReadOnlyList<IDataModelItem> items, Dictionary<string, ICardLevelProgress> cardProgresses, int cardsCount, IConfigCampaignStage stageData = null)
	{
	}

	public VictoryDefeatWindowData(bool isVictory, IReadOnlyList<IDataModelItem> items, int cupsDelta = 0)
	{
	}

	public VictoryDefeatWindowData(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty bossDifficultyConfig, Dictionary<string, ICardLevelProgress> cardProgresses, long damage, long userDamage, bool isKilled)
	{
	}
}
