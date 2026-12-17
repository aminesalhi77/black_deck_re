namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class ConstData
{
	public const string DataSaveFolder = "Saves"; //Field offset: 0x0
	public const int GuildWarGodsAttackDeckCount = 2; //Field offset: 0x0
	public const int AltarSlotIndex = 4; //Field offset: 0x0
	public const int ProfileAvatarCount = 16; //Field offset: 0x0
	public const int BetaTestAvatarId = 15; //Field offset: 0x0
	public const string CardShardStarts = "Shard_"; //Field offset: 0x0
	public const string GodShardStarts = "GodShard_"; //Field offset: 0x0
	public const string AltarShardStarts = "AltarShard_"; //Field offset: 0x0
	public const string CardSkinStarts = "CardSkin_"; //Field offset: 0x0
	public const string LiveOpsEventScoreStarts = "LiveOpsEventScore_"; //Field offset: 0x0
	public const string PlayerDefaultName = "Player"; //Field offset: 0x0
	public const int PlayerDefaultAvatarIndex = 2; //Field offset: 0x0
	public const int GuildWarAttackDeckCount = 3; //Field offset: 0x0
	public const string SummonTypeRegular = "Regular"; //Field offset: 0x0
	public const string SummonTypePremium = "Premium"; //Field offset: 0x0
	public const string SummonTypeHero = "Hero"; //Field offset: 0x0
	public const string SummonTypeGods = "Gods"; //Field offset: 0x0
	public const string SummonTypeSeason = "SeasonFeaturedSummon"; //Field offset: 0x0
	public const string SummonTypeFragment = "Fragment"; //Field offset: 0x0
	public const string SummonTypeFeatured = "Featured"; //Field offset: 0x0
	public static readonly string GameItemTypeBattlePassExp; //Field offset: 0x0
	public const string ServerRequestKey = "ώαȡǶȻ˶ˠ̧̬͋"; //Field offset: 0x0
	public const string ServerResponseKey = "JoTc7y3PZtt1n7Xfms4K"; //Field offset: 0x0
	public const string DiscordLink = "https://discord.gg/QyGpVCV5t8"; //Field offset: 0x0
	public const int Platform = 0; //Field offset: 0x0
	public const string SummonTypeElite = "Elite"; //Field offset: 0x0
	public const int GuildWarDefendDeckCount = 3; //Field offset: 0x0
	public const int GuildWarGodsDefendDeckCount = 1; //Field offset: 0x0
	public const int GodDeckMinCount = 5; //Field offset: 0x0
	public const string LoadingScene = "LoadingScene"; //Field offset: 0x0
	public const string MainScene = "MainScene"; //Field offset: 0x0
	public const string Ascension = "ascension"; //Field offset: 0x0
	public const string LevelUpCard = "levelup"; //Field offset: 0x0
	public const string EvolveCard = "evolve"; //Field offset: 0x0
	public const string TraitLevelUpCard = "trait_levelup"; //Field offset: 0x0
	public const string ConvertCard = "sunshard_convert"; //Field offset: 0x0
	public const string FuseCard = "fuse"; //Field offset: 0x0
	public const string RequestErrorMigrationNotSupport = "Migration not support"; //Field offset: 0x0
	public const int GuildBossDeckCount = 3; //Field offset: 0x0
	public const string TimeFormat = "yyyy-MM-dd\THH:mm:ss.fff\Z"; //Field offset: 0x0
	public const string TimeFormat2 = "yyyy-MM-dd\THH:mm:ss.ff\Z"; //Field offset: 0x0
	public const int MaxDeckCount = 5; //Field offset: 0x0
	public const int AbilitySlotCount = 6; //Field offset: 0x0
	public const int MaxGodRank = 30; //Field offset: 0x0
	public const int MaxGodLevel = 100; //Field offset: 0x0
	public const int GodStarCapacity = 6; //Field offset: 0x0
	public const int SoulMixSacrificeCount = 10; //Field offset: 0x0
	public const int MaxTowerStamina = 1; //Field offset: 0x0
	public const int MaxEquipmentLevel = 16; //Field offset: 0x0
	public const int MaxEquipmentRank = 6; //Field offset: 0x0
	public const int MaxCardRank = 6; //Field offset: 0x0
	public const int GodDeckCapacity = 5; //Field offset: 0x0
	public const int DeckCapacity = 8; //Field offset: 0x0
	public const int DeckCount = 5; //Field offset: 0x0
	public static readonly string GameItemTypeEventScore; //Field offset: 0x8
	public static IReadOnlyList<String> SummonTypes; //Field offset: 0x10
	public static IReadOnlyDictionary<String, SummonRarityType[]> SummonTypesRarities; //Field offset: 0x18
	public static IReadOnlyDictionary<String, ResourceType> SummonChips; //Field offset: 0x20
	public static readonly IReadOnlyList<String> RarityTypeLocalizationKey; //Field offset: 0x28
	public static bool IsTestGods; //Field offset: 0x30
	public static int TestGodsDeckIndex; //Field offset: 0x34

	private static ConstData() { }

	public ConstData() { }

}

