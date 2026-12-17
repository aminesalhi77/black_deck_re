namespace BlackDeck;

public class DataTypes
{
	internal enum CardPropertyMultiplierType
	{
		Strength = 0,
	}

	internal enum CardsSortType
	{
		Stars = 0,
		Rarity = 1,
		Level = 2,
		Strength = 3,
		AttackType = 4,
		Ascension = 5,
		Fraction = 6,
		Count = 7,
	}

	internal enum CurrencyType
	{
		None = 0,
		Real = 1,
		Coin = 2,
		Gem = 3,
		Free = 4,
	}

	internal enum DurationMode
	{
		None = 0,
		Unlimited = 1,
		Daily = 2,
		Weekly = 3,
		Monthly = 4,
		DailyCircle = 5,
		Timed = 6,
		Absolute = 7,
		Flash = 8,
	}

	internal enum GodsSortType
	{
		Stars = 0,
		Level = 1,
		Strength = 2,
		AttackType = 3,
		Health = 4,
		Count = 5,
	}

	internal enum GroupData
	{
		Info = 0,
		Main = 1,
		Levels = 2,
		Missions = 3,
		LiveOps = 4,
		Offers = 5,
		OffersState = 6,
		OffersSegments = 7,
		Cards = 8,
		Equipments = 9,
		Arena = 10,
		ArenaDefend = 11,
		Reward = 12,
		Equipments0 = 13,
		Equipments1 = 14,
		Equipments2 = 15,
		Equipments3 = 16,
		Cards0 = 17,
		Cards1 = 18,
		Cards2 = 19,
		Cards3 = 20,
		ArenaInfo = 21,
		Traits = 22,
		CardClasses = 23,
		Resources = 24,
		Statistics = 25,
		TownHall = 26,
		ActivityRewards = 27,
		Timers = 28,
		Market = 29,
		FragmentSummon = 30,
		Fuse = 31,
		Mail = 32,
		Tower = 33,
		Shop = 34,
		SparringPit = 35,
		GemMine = 36,
		DeckInfo = 37,
		BattlePuzzle = 38,
		Player = 39,
		Feature = 40,
		Gods = 41,
		GodsDecks = 42,
		Tutorial = 43,
		Subscription = 44,
		BaseDecks = 45,
		Guilds = 46,
		GuildBosses = 47,
		GuildWars = 48,
		GuildFragments = 49,
		GuildShop = 50,
		Campaign = 51,
		Dungeons = 52,
		CardSkins = 53,
		Settings = 54,
		GuildChat = 55,
		IAP = 56,
		Offerwall = 57,
		Notifications = 58,
		Seeds = 59,
		Events = 60,
	}

	internal enum Leagues
	{
		Unknown = 0,
		Bronze1 = 1,
		Bronze2 = 2,
		Bronze3 = 3,
		Silver1 = 4,
		Silver2 = 5,
		Silver3 = 6,
		Gold1 = 7,
		Gold2 = 8,
		Gold3 = 9,
		Crystal = 10,
	}

	internal enum MissionType
	{
		Unknown = 0,
		QuestsDaily = 1,
		QuestsWeakly = 2,
		QuestsMonthly = 3,
		ChallengeCard = 4,
		ChallengeArtifact = 5,
		ChallengeDungeon = 6,
		ChallengeArena = 7,
		Mission = 8,
		MissionMilestone = 9,
		CodexProgress = 10,
		EventReward = 11,
		Event = 12,
		ArenaProgress = 13,
		Achievements = 14,
		GuildQuestsDaily = 15,
		FreeBattlePassReward = 16,
		DefaultBattlePassReward = 17,
		PremiumBattlePassReward = 18,
		GrowthFund = 19,
	}

	internal enum OfferDisplayArea
	{
		None = 0,
		All = 1,
		MainMenu = 2,
		Campaign = 3,
		Dungeons = 4,
		Arena = 5,
		OnlyDefeatPopUp = 6,
		CampaingVictoryDefeat = 7,
		DungeonsVictoryDefeat = 8,
		ArenaVictoryDefeat = 9,
		TowerVictoryDefeat = 10,
		RankUp = 11,
		GuildLobby = 12,
		MainMenuAndGuildLobby = 13,
		DailyReward = 14,
	}

	internal enum OfferType
	{
		None = 0,
		SingleOffer = 1,
		DoubleOffer = 2,
		ChainOffer = 3,
		CalendarOffer = 4,
		MultiOffer = 5,
		LoginCalendarOffer = 6,
		NoAdsOffer = 7,
		MoneyBox = 8,
		DefaultBattlePass = 9,
		PremiumBattlePass = 10,
		CustomBehaviour = 11,
		ProgressionOffer = 12,
		GrowthFundOffer = 13,
		CardSkinOffer = 14,
	}

	internal enum PlayerDifficulty
	{
		None = 0,
		Easy = 1,
		Medium = 2,
		Hard = 3,
	}

	internal enum ServerGroupData
	{
		ArenaProfile = 0,
		LiveOpsServer = 1,
		Settings = 2,
	}

	internal enum SourceType
	{
		None = 0,
		LoginPopUp = 1,
		MainMenu = 2,
		Shop = 3,
		FirstPopUp = 4,
		MenuPopUp = 5,
	}


	public DataTypes() { }

}

