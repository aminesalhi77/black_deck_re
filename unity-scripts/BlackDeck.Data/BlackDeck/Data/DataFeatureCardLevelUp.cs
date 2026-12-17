using System.Collections.Generic;

namespace BlackDeck.Data;

public class DataFeatureCardLevelUp : DataFeatureBase
{
	private DataFeatureCardCollection _featureCardCollection;

	private DataFeatureCardLevelCap _featureCardLevelCap;

	internal override void OnInitialize(IDataContext context)
	{
	}

	public IExpCard GetExpCard(ConfigEnums.ResourceType resource, int amount)
	{
		return null;
	}

	public int GetExpFromSacrificeCard(IDeckCard upgradeCard, ICardBase sacrificeCard)
	{
		return 0;
	}

	public int GetExpFromSacrificeResource(IDeckCard upgradeCard, ConfigEnums.ResourceType resource)
	{
		return 0;
	}

	public ConfigEnums.ResourceType GetLevelUpPriceResourceType()
	{
		return ConfigEnums.ResourceType.Experience;
	}

	public int GetLevelUpPrice(IDeckCard card, IReadOnlyList<ICardBase> sacrificeCards)
	{
		return 0;
	}

	public Dictionary<string, ICardLevelProgress> GetCardExpForCampaignStage(int level, int difficulty, bool isWin, IReadOnlyList<string> cards, IGameTime gameTime, int countExpBunus = 1)
	{
		return null;
	}

	public Dictionary<string, ICardLevelProgress> GetCardExpForDungeonStage(string eventId, int level, bool isWin, IReadOnlyList<string> cards, IGameTime gameTime, int countExpBunus = 1)
	{
		return null;
	}

	public Dictionary<string, ICardLevelProgress> GetCardExpForAfterBattle(IDataCardUpgradeAfterBattleConfig upgradeAfterBattle, IGameTime gameTime, bool isWin, IReadOnlyList<string> cards)
	{
		return null;
	}

	public ICardLevelProgress GetCardLevelProgress(int totalExp, IDeckCard card)
	{
		return null;
	}

	public ICardLevelProgress GetCardLevelProgress(IDeckCard card, int craftedExp)
	{
		return null;
	}

	public int GetCardTotalExp(IDeckCard card)
	{
		return 0;
	}

	private int ExpSum(IDeckCard card, int level)
	{
		return 0;
	}

	private bool IsXpBoost(IGameTime time)
	{
		return false;
	}
}
