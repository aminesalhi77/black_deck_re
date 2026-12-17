using System.Collections.Generic;

namespace BlackDeck.Data;

public class DataFeatureCardCollection : DataFeatureBase
{
	private DataFeatureArena _dataFeatureArena;

	public int UnitsPoolCount => 0;

	public int HeroesPoolCount => 0;

	public int MaxUnitsPoolAmount => 0;

	public int MaxHeroesPoolAmount => 0;

	public bool IsUnitsMaxPool => false;

	public bool IsHeroesMaxPool => false;

	public IReadOnlyList<IDeckCard> Cards { get; private set; }

	internal override void OnInitialize(IDataContext context)
	{
	}

	public void SetCards(IReadOnlyList<IDeckCard> cards)
	{
	}

	public IDeckCard GetCard(string cardId)
	{
		return null;
	}

	public List<IDeckCard> GetCards(IEnumerable<string> cardIds)
	{
		return null;
	}

	public IExpCard GetResourceCard(ConfigEnums.ResourceType resourceType, int amount, bool isMergeResource = false)
	{
		return null;
	}

	public IDeckCard CreateDeckCard(IStageCardsConfig inCard)
	{
		return null;
	}

	public IDeckCard CreateDeckCardGuildBoss(IStageCardsConfig inCard, ConfigEnums.BattleTeamType team = ConfigEnums.BattleTeamType.Enemy)
	{
		return null;
	}

	public IDeckCard CreateDeckCardGods(string name, bool isNotCollected, ConfigEnums.BattleTeamType team = ConfigEnums.BattleTeamType.Ally)
	{
		return null;
	}

	public IDeckCard CreateMaxDeckCardGods(string name, bool isNotCollected)
	{
		return null;
	}

	public IDeckCard CreateDeckCard(string name, int rank = 1, int level = 1, int exp = 0, int ascension = 0, IReadOnlyList<int> abilityLevels = null, IReadOnlyList<IDataModelEquipment> equipments = null, ConfigEnums.BattleTeamType team = ConfigEnums.BattleTeamType.Ally, bool inCage = false, int foilLevel = 0, bool isSupportFoil = true, IDataModelArenaPlayer arenaPlayer = null, string cardId = "", int traitLevel = 0, string? skinId = null)
	{
		return null;
	}

	public IDeckCard CreateDeckCardGods(IDeckCard inCard, bool isNotCollected)
	{
		return null;
	}

	public IDeckCard GetDeckCard(IDataModelCard dataDeckCard, ConfigEnums.BattleTeamType team = ConfigEnums.BattleTeamType.Ally, IDataModelArenaPlayer arenaPlayer = null, bool inCage = false, IStageCardsConfig stageCardConfig = null, bool isSupportFoil = true, bool isDead = false, bool isNotCollected = false, int traitLevel = 0, string? skinId = null)
	{
		return null;
	}

	private DataDeckCardLocal GetDeckCardLocal(string configId, int rank = 1, int level = 1, int exp = 0, int ascension = 0, IReadOnlyList<int> abilityLevels = null, IReadOnlyList<IDataModelEquipment> equipments = null, int foilLevel = 0, string cardId = "")
	{
		return null;
	}

	public IDeckCard CreateDeckCard(IDataModelCard dataDeckCard, ConfigEnums.BattleTeamType team = ConfigEnums.BattleTeamType.Ally, IDataModelArenaPlayer arenaPlayer = null, bool isDead = false)
	{
		return null;
	}

	public IDeckCard CreateDeckCard(IDeckCard inCard)
	{
		return null;
	}

	public IReadOnlyList<IDeckCard> CreateDeckCards(IReadOnlyList<IDataModelCard> dataDeckCards, ConfigEnums.BattleTeamType team = ConfigEnums.BattleTeamType.Enemy, IDataModelArenaPlayer arenaPlayer = null)
	{
		return null;
	}

	public IReadOnlyList<IDeckCard> CreateDeckCardsGods(IReadOnlyList<IDataModelCard> dataDeckCards, bool isNotCollected, ConfigEnums.BattleTeamType team = ConfigEnums.BattleTeamType.Enemy, IDataModelArenaPlayer arenaPlayer = null)
	{
		return null;
	}

	public IDeckCard CreateDeckCardGods(IDataModelCard dataDeckCard, bool isNotCollected, ConfigEnums.BattleTeamType team = ConfigEnums.BattleTeamType.Ally, IDataModelArenaPlayer arenaPlayer = null)
	{
		return null;
	}
}
