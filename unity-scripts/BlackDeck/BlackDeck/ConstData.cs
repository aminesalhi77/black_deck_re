using System.Collections.Generic;

namespace BlackDeck;

public class ConstData
{
	public const string DataSaveFolder = "Saves";

	public const string LoadingScene = "LoadingScene";

	public const string MainScene = "MainScene";

	public const string Ascension = "ascension";

	public const string LevelUpCard = "levelup";

	public const string EvolveCard = "evolve";

	public const string TraitLevelUpCard = "trait_levelup";

	public const string ConvertCard = "sunshard_convert";

	public const string FuseCard = "fuse";

	public const string RequestErrorMigrationNotSupport = "Migration not support";

	public const int MaxDeckCount = 5;

	public const string TimeFormat = "yyyy-MM-dd\\THH:mm:ss.fff\\Z";

	public const string TimeFormat2 = "yyyy-MM-dd\\THH:mm:ss.ff\\Z";

	public const int MaxCardRank = 6;

	public const int AbilitySlotCount = 6;

	public const int MaxGodRank = 30;

	public const int MaxGodLevel = 100;

	public const int GodStarCapacity = 6;

	public const int SoulMixSacrificeCount = 10;

	public const int MaxTowerStamina = 1;

	public const int MaxEquipmentLevel = 16;

	public const int MaxEquipmentRank = 6;

	public const int DeckCount = 5;

	public const int DeckCapacity = 8;

	public const int GodDeckCapacity = 5;

	public const int GodDeckMinCount = 5;

	public const int GuildBossDeckCount = 3;

	public const int GuildWarDefendDeckCount = 3;

	public const int GuildWarAttackDeckCount = 3;

	public const int GuildWarGodsAttackDeckCount = 2;

	public const int GuildWarGodsDefendDeckCount = 1;

	public const int AltarSlotIndex = 4;

	public const int ProfileAvatarCount = 16;

	public const int BetaTestAvatarId = 15;

	public const string CardShardStarts = "Shard_";

	public const string GodShardStarts = "GodShard_";

	public const string AltarShardStarts = "AltarShard_";

	public const string CardSkinStarts = "CardSkin_";

	public const string LiveOpsEventScoreStarts = "LiveOpsEventScore_";

	public const string PlayerDefaultName = "Player";

	public const int PlayerDefaultAvatarIndex = 2;

	public const string SummonTypeRegular = "Regular";

	public const string SummonTypeElite = "Elite";

	public const string SummonTypePremium = "Premium";

	public const string SummonTypeHero = "Hero";

	public const string SummonTypeGods = "Gods";

	public const string SummonTypeSeason = "SeasonFeaturedSummon";

	public const string SummonTypeFragment = "Fragment";

	public const string SummonTypeFeatured = "Featured";

	public static readonly string GameItemTypeBattlePassExp;

	public static readonly string GameItemTypeEventScore;

	public static IReadOnlyList<string> SummonTypes;

	public static IReadOnlyDictionary<string, ConfigEnums.SummonRarityType[]> SummonTypesRarities;

	public static IReadOnlyDictionary<string, ConfigEnums.ResourceType> SummonChips;

	public const string ServerRequestKey = "ώαȡǶȻ\u02f6ˠ\u034b\u0327\u032c";

	public const string ServerResponseKey = "JoTc7y3PZtt1n7Xfms4K";

	public static readonly IReadOnlyList<string> RarityTypeLocalizationKey;

	public const string DiscordLink = "https://discord.gg/QyGpVCV5t8";

	public const int Platform = 0;

	public static bool IsTestGods;

	public static int TestGodsDeckIndex;
}
