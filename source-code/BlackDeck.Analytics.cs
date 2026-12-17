using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using BlackDeck.Data;
using BlackDeck.UI;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Newtonsoft.Json.Linq;
using Sentry;
using UnityEngine;

[assembly: AssemblyVersion("0.0.0.0")]
namespace Microsoft.CodeAnalysis
{
	internal sealed class EmbeddedAttribute : Attribute
	{
		public EmbeddedAttribute()
		{
			throw null;
		}
	}
}
namespace System.Runtime.CompilerServices
{
	internal sealed class NullableAttribute : Attribute
	{
		public readonly byte[] NullableFlags;

		public NullableAttribute(byte P_0)
		{
			throw null;
		}

		public NullableAttribute(byte[] P_0)
		{
			throw null;
		}
	}
	internal sealed class NullableContextAttribute : Attribute
	{
		public readonly byte Flag;

		public NullableContextAttribute(byte P_0)
		{
			throw null;
		}
	}
}
internal class UnitySourceGeneratedAssemblyMonoScriptTypes_v1
{
	private struct MonoScriptData
	{
		public byte[] FilePathsData;

		public byte[] TypesData;

		public int TotalTypes;

		public int TotalFiles;

		public bool IsEditorOnly;
	}

	[MethodImpl((MethodImplOptions)256)]
	private static MonoScriptData Get()
	{
		throw null;
	}

	public UnitySourceGeneratedAssemblyMonoScriptTypes_v1()
	{
		throw null;
	}
}
namespace BlackDeck.Analytics
{
	public class AnalyticsParamsConst
	{
		public const string Bastion = "bastion";

		public const string Battle = "battle";

		public const string EmptySlot = "empty_slot";

		public const string Fail = "fail";

		public const string Exit = "exit";

		public const string ExitReason = "exit_reason";

		public const string Balance = "balance";

		public const string SlotNum = "slot_num";

		public const string Group = "group";

		public const string Try = "try";

		public const string IsMvpDefense = "is_mvp_defense";

		public const string IsMvpOffense = "is_mvp_offense";

		public const string Reason = "reason";

		public const string UserId = "user_id";

		public const string VsUserId = "vs_user_id";

		public const string DayNum = "day_num";

		public const string IsActiveWar = "is_active_war";

		public const string Source = "source";

		public const string SourceId = "source_id";

		public const string Rarity = "rarity";

		public const string AscendedStars = "ascended_stars";

		public const string IsChampion = "is_champion";

		public const string Name = "name";

		public const string Level = "level";

		public const string Power = "power";

		public const string AscentionLvl = "ascention_lvl";

		public const string EvolutionLvl = "evolution_lvl";

		public const string Rays = "rays";

		public const string Stars = "stars";

		public const string Skills = "skills";

		public const string SkillType = "skill_type";

		public const string Equipment = "equipment";

		public const string FoilLvl = "foil_lvl";

		public const string CardEvolveLevel = "card_evolve_level";

		public const string CardLevel = "card_level";

		public const string CardName = "card_name";

		public const string CardId = "cardId";

		public const string CardInfo = "card_info";

		public const string CardsTotal = "cards_total";

		public const string CardsAlive = "cards_alive";

		public const string FreeDeckSlots = "free_deck_slots";

		public const string DeckpowersOffense = "deckpowers_offense";

		public const string DeckpowersDefense = "deckpowers_defense";

		public const string IsDefenseDeck = "is_defense_deck";

		public const string IsAttackDeck = "is_attack_deck";

		public const string DeckPower = "deckpower";

		public const string PrevDeckpower = "prev_deckpower";

		public const string VsDeckpower = "vs_deckpower";

		public const string DeckPowerGuild = "deckpower_guild";

		public const string VsGuildId = "vs_guild_id";

		public const string GuildId = "guild_id";

		public const string GuildLevel = "guild_level";

		public const string GuildUsers = "guild_users";

		public const string GuildChampions = "guild_champions";

		public const string GuildName = "guild_name";

		public const string ListFoundGuild = "list_found_guild";

		public const string ListFoundGuildType = "list_found_guild_type";

		public const string GuildOfficerRoleType = "guild_officer_role_type";

		public const string GuildRoleType = "guild_role_type";

		public const string GuildDeckNum = "guild_deck_num";

		public const string WarPoints = "war_points";

		public const string WarPointsClaimed = "war_points_claimed";

		public const string WarId = "war_id";

		public const string GuildShopListStats = "guild_shop_list_stats";

		public const string WasWon = "was_won";

		public const string RefreshType = "refresh_type";

		public const string BossDifficulty = "boss_difficulty";

		public const string BossId = "boss_id";

		public const string BossType = "boss_type";

		public const string BossStats = "boss_stats";

		public const string ChestType = "chest_type";

		public const string IsExtraChest = "is_extra_chest";

		public const string UnlockedChest = "unlocked_chest";

		public const string Users = "users";

		public const string Id = "id";

		public const string Deck = "deck";

		public const string DeckId = "deck_id";

		public const string DeckType = "deck_type";

		public const string DeckCategory = "deck_category";

		public const string Decks = "decks";

		public const string Shard = "shard";

		public const string God = "god";

		public const string Regular = "regular";

		public const string AltarHp = "altar_hp";

		public const string VsAltarHp = "vs_altar_hp";

		public const string RewardsList = "rewards_list";

		public const string Type = "type";

		public const string IntroType = "intro_type";

		public const string Language = "language";

		public const string QuestId = "quest_id";

		public const string OldAvatar = "old_avatar";

		public const string NewAvatar = "new_avatar";

		public const string League = "league";

		public const string LeagueOld = "league_old";

		public const string MaxStage = "max_stage";

		public const string PurchId = "purch_id";

		public const string PurchCount = "purch_count";

		public const string PurchLimit = "purch_limit";

		public const string Amount = "amount";

		public const string IsFree = "is_free";

		public const string FoilPrice = "foil_price";

		public const string Foil = "foil";

		public const string Resource = "resource";

		public const string IsPlayoffDay = "is_playoff_day";

		public const string Currency = "currency";

		public const string Currencies = "currencies";

		public const string CurrenciesObtain = "currencies_obtain";

		public const string CurrenciesSpend = "currencies_spend";

		public const string PackId = "pack_id";

		public const string ProductId = "product_id";

		public const string OrderId = "order_id";

		public const string ShopId = "shop_id";

		public const string ShopTab = "shop_tab";

		public const string LimitType = "limit_type";

		public const string Category = "category";

		public const string SourceScreen = "source_screen";

		public const string PopUpName = "popup_name";

		public const string Class = "class";

		public const string ClassLvl = "class_lvl";

		public const string ClassTrait = "class_trait";

		public const string ClassTraitLvl = "class_trait_lvl";

		public const string ClassLvlType = "class_lvl_type";

		public const string Rank = "rank";

		public const string MaxLevelEpic = "max_level_epic";

		public const string MaxLevelLegendary = "max_level_legendary";

		public const string EpicCardsInCollection = "epic_cards_in_collection";

		public const string LegendaryCardsInCollection = "legendary_cards_in_collection";

		public const string IsTrait = "is_trait";

		public const string AbilityPowerPoints = "abilityPowerPoints";

		public const string ArtifactSetCount = "artifactSetCount";

		public const string BaseStrength = "base_strength";

		public const string MultStrength = "mult_strength";

		public const string CritChance = "crit_chance";

		public const string ArtifactCritChance = "artifact_crit_chance";

		public const string CritDamage = "crit_damage";

		public const string ArtifactCritDamage = "artifact_crit_damage";

		public const string AntiCritDamage = "anti_crit_damage";

		public const string AntiCritChance = "anti_crit_chance";

		public const string IsMaxUpgrade = "is_max_upgrade";

		public const string ScreenId = "screen_id";

		public const string Skins = "skins";

		public const string PrimaryStat = "primary_stat";

		public const string PrimaryValue = "primary_value";

		public const string BonusStat = "bonus_stat";

		public const string BonusValue = "bonus_value";

		public const string IsSelected = "is_selected";

		public const string SkinIdBefore = "skin_id_before";

		public const string SkinIdAfter = "skin_id_after";

		public AnalyticsParamsConst()
		{
			throw null;
		}
	}
	public class AnalyticsConst
	{
		public class TutorialStates
		{
			public const int Skipped = 0;

			public const int Start = -1;

			public const int Finish = -2;

			public const int StageStart1 = 1;

			public const int StageFinish1 = 2;

			public const int StageStart2 = 3;

			public const int StageFinish2 = 4;

			public const int StageStart3 = 5;

			public const int StageFinish3 = 6;

			public const int StageStart4 = 7;

			public const int StageFinish4 = 8;

			public const int StageStart5 = 9;

			public const int StageFinish5 = 10;

			public const int StageStart6 = 11;

			public const int StageFinish6 = 12;

			public const int StageStart7 = 13;

			public const int StageFinish7 = 14;

			public const int StageStart8 = 15;

			public const int StageFinish8 = 16;

			public TutorialStates()
			{
				throw null;
			}
		}

		public const string BattleId = "battle_id";

		public const string BattleType = "battle_type";

		public const string PlaceId = "place_id";

		public const string LevelId = "level_id";

		public const string Campaign = "campaign";

		public const string Arena = "arena";

		public const string Event = "event";

		public const string Tower = "tower";

		public const string InitiatePayment = "InitiatePayment";

		public const string FailedPayment = "FailedPayment";

		public const string InvalidPayment = "InvalidPayment";

		public const string InAppPrice = "InAppPrice";

		public const string PaymentId = "PaymentId";

		public const string InAppName = "InAppName";

		public const string InAppCurrencyISOCode = "InAppCurrencyISOCode";

		public const string OrderId = "orderId";

		public const string Error = "Error";

		public const string Message = "Message";

		public const string OfferId = "offer_id";

		public const string StoreId = "store_id";

		public const string ProductId = "product_id";

		public const string StageWin = "stage_win";

		public const string StageStart = "stage_start";

		public const string StageExit = "stage_exit";

		public const string StaminaPurchased = "Stamina_purchased";

		public const string DeckSlotPurchased = "collection_expand";

		public const string StaminaFinished = "Stamina_finished";

		public const string Tap = "_tap";

		public const string CardCollect = "card_collect";

		public const string CardLevelUp = "card_levelup";

		public const string CardEvolve = "card_evolve";

		public const string CardSacrifice = "card_sacrifice";

		public const string ArenaStart = "arena_start";

		public const string ArenaWin = "arena_win";

		public const string ArenaExit = "arena_exit";

		public const string LeagueChange = "league_change";

		public const string MissionComplete = "Mission_complete";

		public const string MissionSkip = "Mission_skip";

		public const string EventStart = "event_start";

		public const string EventExit = "event_exit";

		public const string EventWin = "event_win";

		public const string RealPayment = "RealPayment";

		public const string ValidatePayment = "ValidatePayment";

		public const string ConsumePayment = "ConsumePayment";

		public const string ApplyPaymentItems = "ApplyPaymentItems";

		public const string RankUp = "rank_up";

		public const string TutorialStep = "TutorialStep";

		public const string TutorialStart = "TutorialStart";

		public const string TutorialCompleteMain = "TutorialCompleteMain";

		public const string TutorialStartStage = "TutorialStartStage";

		public const string TutorialCompleteStage = "TutorialCompleteStage";

		public const string TutorialStartStep = "TutorialStartStep";

		public const string TutorialCompleteStep = "TutorialCompleteStep";

		public const string SummonSubmenuTap = "Summon_submenu_tap";

		public const string SummonSkipTap = "Summon_skip_tap";

		public const string BundlesRequested = "Bundles_requested";

		public const string BundlesDownloaded = "Bundles_downloaded";

		public const string SettingsTap = "Settings_tap";

		public const string SoundsTap = "Sounds_tap";

		public const string MusicTap = "Music_tap";

		public const string HapticTap = "Haptic_tap";

		public const string NotifTap = "Notif_tap";

		public const string ConsecutiveDays = "first_day_session";

		public const string DecksStats = "decks_stats";

		public const string CurrencyMovement = "currency_movement";

		public const string Movement = "movement";

		public const string Resource = "resource";

		public const string Class = "class";

		public const string Amount = "amount";

		public const string Source = "source";

		public const string SourceId = "source_id";

		public const string MaxStage = "max_stage";

		public const string Rank = "rank";

		public const string Coins = "coins";

		public const string Gems = "gems";

		public const string DeckPower = "deck_power";

		public const string Purchases = "purchases";

		public const string BattleInfo = "battle_info";

		public const string BattleLog = "battle_log";

		public const string NakamaLogin = "nakama_login";

		public const string FBLogin = "fb_login";

		public const string GPGLogin = "gpg_login";

		public const string FBLogout = "fb_logout";

		public const string GPGLogout = "gpg_logout";

		public const string CollectionLimitReached = "collection_limit_reached";

		public const string CardSummon = "card_summon";

		public const string Summon = "summon";

		public const string AutoPlayPower = "autoplay_power";

		public const string AutoPlayMode = "autoplay_mode";

		public const string DeckChange = "deck_change";

		public const string CardMissed = "card_missed";

		public const string CardAscention = "card_ascention";

		public const string EquipCard = "equip_card";

		public const string UnequipCard = "unequip_card";

		public const string EquipmentLevelUp = "equipment_levelup";

		public const string SkillsUpgrade = "skills_upgrade";

		public const string CraftSoulstone = "craft_soulstone";

		public const string ClaimMissionReward = "claim_mission_reward";

		public const string MissionCompleted = "mission_completed";

		public const string ClaimReward = "claim_reward";

		public const string ClaimActivityReward = "claim_activity_reward";

		public const string PopupAttackTypes = "popup.attack_types";

		public const string PopupUnequip = "popup.unequip";

		public const string PopupSacrificeUnequip = "popup.sacrifice_unequip";

		public const string PopupChapter = "popup.chapter";

		public const string GemsPurchase = "gems_purchase";

		public const string EquipmentSold = "equipment_sold";

		public const string SkipBattle = "skip_battle";

		public const string EquipmentDrop = "equipment_drop";

		public const string ShowScreen = "screen_show";

		public const string ScreenClose = "screen_close";

		public const string ShowPopup = "popup_show";

		public const string ShopPackPurchase = "shop_pack_purchase";

		public const string GoldenPassActivation = "goldenpass_activation";

		public const string GoldenPassCheck = "goldenpass_check";

		public const string IsSubscriptionExpired = "is_expired";

		public const string IsSubscriptionCancelled = "is_cancelled";

		public const string IsSubscriptionFreeTrial = "is_free_trial";

		public const string IsSubscriptionAutoRenewing = "is_auto_renewing";

		public const string SkipBattleStart = "skip_battle_start";

		public const string SkipBattleEnd = "skip_battle_end";

		public const string UserSegmentChange = "user_segment_change";

		public const string CurrentSegment = "current_segment";

		public const string ArenaRefresh = "arena_refresh";

		public const string UpgradeFactionStrength = "upgrade_faction_strength";

		public const string ArenaDefenseResult = "arena_defense_result";

		public const string PitSlotUpgrade = "pit_slot_upgrade";

		public const string PitCardMove = "pit_card_move";

		public const string PitLevelUpAvailable = "pit_level_up_available";

		public const string MarketSlotUnlock = "market_slot_unlock";

		public const string MarketPurchase = "market_purchase";

		public const string MarketRefresh = "market_refresh";

		public const string GemMineUpgrade = "gem_mine_upgrade";

		public const string Fusion = "card_fusion";

		public const string HeroSuicide = "hero_suicide";

		public const string XpBoostTurn = "xp_boost_turn";

		public const string LiveopsEnd = "liveops_end";

		public const string ShardsIncome = "shards_income";

		public const string ShardsOutcome = "shards_outcome";

		public const string EquipmentOfferPick = "equipment_offer_pick";

		public const string MailNew = "mail_new";

		public const string MailRead = "mail_read";

		public const string MailClaim = "mail_claim";

		public const string AvailableMails = "available_mails";

		public const string LiveOpsGetPoints = "liveops_get_points";

		public const string LiveOpsNewTier = "liveops_new_tier";

		public const string LiveOpsGetLoot = "liveops_get_loot";

		public const string RateUsShow = "Rate_us_show";

		public const string CollectionEquipmentStats = "collection_equipment_stats";

		public const string DeckEquipmentStats = "deck_equipment_stats";

		public const string InventoryEquipmentStats = "inventory_equipment_stats";

		public const string PopUpAction = "pop_up_action";

		public const string CheatDetected = "cheat_detected";

		public const string MinigameUnlocked = "minigame_unlocked";

		public const string TapOnMinigame = "tap_on_minigame";

		public const string MinigameStart = "minigame_start";

		public const string MinigameWin = "minigame_win";

		public const string MinigameFail = "minigame_fail";

		public const string MinigameFailTap = "minigame_fail_tap";

		public const string MinigameExit = "minigame_exit";

		public const string MahjongStart = "mahjong_start";

		public const string MahjongWin = "mahjong_win";

		public const string MahjongExit = "mahjong_exit";

		public const string EventWindowOpen = "event_window_open";

		public const string EventsStatusInfo = "events_status_info";

		public const string EventsTap = "events_tap";

		public const string EventParticipationWarning = "event_participation_warning";

		public const string EventPointsIncome = "event_points_income";

		public const string LeaderboardRefresh = "leaderboard_refresh";

		public const string ClaimTournamentReward = "claim_tournament_reward";

		public const string TournamentFinished = "tournament_finished";

		public const string VictoryDefeatWindow = "victory_defeat_window";

		public const string AutoEquipDeck = "deck_autoequip";

		public const string UndoAutoEquipDeck = "undo_deck_autoequip";

		public const string AutoEquipCard = "autoequip_card";

		public const string UndoAutoEquip = "undo_autoequip";

		public const string ClaimRewardedVideoLoot = "claim_rewarded_video_loot";

		public const string ClaimRewardedVideoStamina = "claim_rewarded_video_stamina";

		public const string RewardedVideoAvailable = "rewarded_video_available";

		public const string AdRewardedPrefix = "ad_rewarded_";

		public const string ShowAdReward = "show_ad_rewarded";

		public const string ClaimDailyMilestoneReward = "claim_daily_milestone_reward";

		public const string TapOnButton = "tap_on_button";

		public const string ConfigUpdated = "config_updated";

		public const string PlayerNameChanged = "player_name_changed";

		public const string LanguageChanged = "language_changed";

		public const string DeviceIdSwap = "device_id_swap";

		public const string DeviceIdLink = "device_id_link";

		public const string PlayerRankProgress = "player_rank_progress";

		public const string AvatarChangeTap = "Avatar_change_tap";

		public const string CardFoil = "card_foil";

		public const string CardFoilUndo = "card_foil_undo";

		public const string FoilLevelPurchase = "foil_level_purchase";

		public const string ArenaSeasonComplete = "arena_season_complete";

		public const string ArenaSeasonStart = "arena_season_start";

		public const string ArenaChestClaim = "arena_chest_claim";

		public const string ExecutionStepComplete = "execution_step_complete";

		public const string ExecutionStepName = "step_name";

		public const string ExecutionStepDuration = "step_duration";

		public const string PushNotificationReceived = "push_notification_received";

		public const string PushNotificationSend = "push_notification_send";

		public const string PushNotificationOpen = "push_notification_open";

		public const string TimerAcceleration = "timer_acceleration";

		public const string RewardedVideoSkip = "rewarded_video_skip";

		public const string GuildCreate = "guild_create";

		public const string GuildStats = "guild_stats";

		public const string GuildChange = "guild_change";

		public const string GuildSearch = "guild_search";

		public const string GuildChangeRoleType = "guild_change_role_type";

		public const string GuildJoin = "guild_join";

		public const string GuildLeave = "guild_leave";

		public const string GuildKick = "guild_kick";

		public const string GuildRequestJoin = "guild_request_join";

		public const string GuildRequestJoinReply = "guild_request_join_reply";

		public const string GuildFragmentsHelpRequest = "guild_fragments_help_request";

		public const string GuildFragmentsHelpRequestDonate = "guild_fragments_help_request_donate";

		public const string GuildMessage = "guild_message";

		public const string GuildUpdateAnnouncement = "guild_update_announcement";

		public const string GuildXpIncome = "guild_xp_income";

		public const string GuildLevelUp = "guild_level_up";

		public const string GuildQuestCompleted = "guild_quest_completed";

		public const string ClaimGuildQuestReward = "claim_guild_quest_reward";

		public const string GuildShopRefresh = "guild_shop_refresh";

		public const string GuildShopPurchase = "guild_shop_purchase";

		public const string ClaimGuildBossReward = "claim_guild_boss_reward";

		public const string BossStart = "boss_start";

		public const string BossWin = "boss_win";

		public const string BossExit = "boss_exit";

		public const string GuildBossDifficultyUnlocked = "guild_boss_difficulty_unlocked";

		public const string GuildBossChestUnlocked = "guild_boss_chest_unlocked";

		public const string BattleLogGuildBoss = "battle_log_guild_boss";

		public const string GuildChangeChampionStatus = "guild_change_champion_status";

		public const string GuildLoseChampionStatus = "guild_lose_champion_status";

		public const string ClaimGuildWarsReward = "claim_guild_wars_reward";

		public const string GuildWarsPointsIncome = "guild_wars_points_income";

		public const string GuildWarsSeasonComplete = "guild_wars_season_complete";

		public const string GuildWarsOffenseDeck = "guild_wars_offense_deck";

		public const string GuildWarsDefenseDeck = "guild_wars_defense_deck";

		public const string GuildWarsDefenseRemove = "guild_wars_defense_remove";

		public const string GuildWarsDeckChange = "guild_wars_deck_change";

		public const string GuildWarsOffenseDecksStats = "guild_wars_offense_decks_stats";

		public const string GuildWarsDefenseDecksStats = "guild_wars_defense_decks_stats";

		public const string GuildWarsFightStart = "guild_wars_fight_start";

		public const string GuildWarsFightWin = "guild_wars_fight_win";

		public const string GuildWarsFightExit = "guild_wars_fight_exit";

		public const string GuildWarsFightEmptySlot = "guild_wars_fight_empty_slot";

		public const string BattleChangedXpCard = "battle_changed_xp_card";

		public const string BrewChangedXpCard = "brew_changed_xp_card";

		public const string CardChangedXpCard = "card_changed_xp_card";

		public const string PitChangedXpCard = "pit_changed_xp_card";

		public const string FortuneWheelSpin = "fortune_wheel_spin";

		public const string PiggyBankCompleted = "piggy_bank_completed";

		public const string LuckyBoardShow = "lucky_board_show";

		public const string LuckyBoardSpin = "lucky_board_spin";

		public const string BuildNumber = "build_number";

		public const string EnvironmentChanged = "environment_changed";

		public const string ClaimCodexReward = "claim_codex_reward";

		public const string NetworkRequestSend = "network_request_client_send";

		public const string NetworkRequestComplete = "network_request_client_complete";

		public const string OfferwallAction = "offerwall_action";

		public const string OfferwallRevenue = "offerwall_revenue";

		public const string BattlePassExpIncome = "battle_pass_xp_income";

		public const string BattlePassLevelUp = "battle_pass_level_up";

		public const string BattlePassStats = "battle_pass_stats";

		public const string BattlePassChestUnlock = "battle_pass_chest_unlock";

		public const string BattlePassChestClaim = "battle_pass_chest_claim";

		public const string BattlePassTournamentWindowOpen = "battle_pass_tournament_window_open";

		public const string CampaignOfferRewardUnlock = "campaign_offer_reward_unlock";

		public const string CampaignOfferRewardClaim = "campaign_offer_reward_claim";

		public const string ProgressionOfferStats = "progression_offer_stats";

		public const string SubscriptionsInfo = "subscription_info";

		public const string AvailableOffers = "available_offers";

		public const string OfferTriggered = "offer_triggered";

		public const string TempleStart = "temple_start";

		public const string TempleExit = "temple_exit";

		public const string TempleResume = "temple_resume";

		public const string TempleWin = "temple_win";

		public const string TemplePickaxeOutcome = "temple_pickaxe_outcome";

		public const string ABTest = "ab_test";

		public const string RemoteConfigUpdated = "remote_config_updated";

		public const string Operation = "operation";

		public const string GodCardCollect = "god_card_collect";

		public const string GodCardLevelUp = "god_card_levelup";

		public const string GodCardPromotion = "god_card_promotion";

		public const string GodCardStarCompleted = "god_card_star_completed";

		public const string GodsCollectionStats = "gods_collection_stats";

		public const string GodsDeckCreate = "gods_deck_create";

		public const string UpgradeClassStrength = "upgrade_class_strength";

		public const string UpgradeCardMaxLevel = "updrade_card_max_level";

		public const string ClassLevelUp = "class_level_up";

		public const string TrophyRoadRewardStatus = "trophy_road_reward_status";

		public const string DeepLink = "deeplink";

		public const string PurchaseTap = "purchase_tap";

		public const string SkinObtain = "skin_obtain";

		public const string SkinUpgrade = "skin_upgrade";

		public const string SkinAssign = "skin_assign";

		public const string SkinReset = "skin_reset";

		public const string SkinViewChange = "skin_view_change";

		public AnalyticsConst()
		{
			throw null;
		}
	}
	internal class AnalyticsModule : IAnalytics, IModuleInitialize, IModule, IModuleDestroy, IDataAnalytics
	{
		private enum LoginType
		{
			None,
			GC,
			GPG,
			FB,
			DeviceID
		}

		[StructLayout((LayoutKind)3)]
		private struct <<WaitLogsToWriteAndReportToCrashlytics>g__AsyncWaitAndThenSend|356_0>d : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskVoidMethodBuilder <>t__builder;

			public string sendMessage;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <<WaitLogsToWriteAndReportToCrashlytics>g__AsyncWaitAndThenSend|357_0>d : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskVoidMethodBuilder <>t__builder;

			public Exception sendException;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private static readonly Dictionary<string, object> EventData;

		private static readonly Dictionary<string, object> ExtraEventData;

		private static readonly List<IAnalyticService> AnalyticServices;

		private IFeatureBattle _featureBattle;

		private IFeatureCardCollection _featureCardCollection;

		private IFeatureDecks _featureDecks;

		private IFeatureEquipmentCollection _featureEquipmentCollection;

		private IFeatureFoil _featureFoil;

		private IFeatureLevelUpEquipment _featureLevelUpEquipment;

		private IFeatureCampaign _featureCampaign;

		private IFeatureDungeons _featureDungeons;

		private IFeatureMiniGames _featureMiniGames;

		private IFeatureLiveOps _featureLiveOps;

		private IFeatureAdRewards _featureAdRewards;

		private IFeatureApplication _featureApplication;

		private IFeaturePreBattleWindows _featurePreBattleWindows;

		private IFeatureArena _featureArena;

		private IFeatureTimer _featureTimer;

		private IFeatureGuilds _featureGuilds;

		private IXPBoostFeature _xpBoostFeature;

		private IFeatureSubscribe _featureSubscribe;

		private IFeatureCardLevelUp _featureCardLevelUp;

		private IFeatureMoneyBox _featureMoneyBox;

		private IFeatureGuildBoss _featureGuildBoss;

		private IFeatureBattlePass _featureBattlePass;

		private IFeatureOffers _featureOffers;

		private IFeatureIAP _featureIAP;

		private IFeatureGuildWar _featureGuildWar;

		private IFeatureTower _featureTower;

		private IFeatureGods _featureGods;

		private IFeatureGodsDecks _featureGodsDecks;

		private IFeatureFastSacrifice _featureFastSacrifice;

		private IFeatureSentry _featureSentry;

		private IFeatureCardSkins _featureCardSkins;

		private IFeatureSettings _featureSettings;

		private IFeatureResources _featureResources;

		private IFeatureCardsStats _featureCardsStats;

		private static LoginType _oldLogin;

		private static LoginType _currentLogin;

		private readonly Dictionary<ConfigEnums.RarityType, string> _rarityTypeCache;

		private readonly Dictionary<ConfigEnums.AbilityStatsType, string> _abilityStatsTypeCache;

		private static readonly ILogger ErrorLogger;

		private static string GetLeagueInfo
		{
			get
			{
				throw null;
			}
		}

		public string GameHash
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public bool Initialized
		{
			get
			{
				throw null;
			}
		}

		public int CountUsualSteps
		{
			get
			{
				throw null;
			}
		}

		public int CountStepsAutoPlay
		{
			get
			{
				throw null;
			}
		}

		public int Order
		{
			get
			{
				throw null;
			}
		}

		public AnalyticsModule()
		{
			throw null;
		}

		public void OnInitialize()
		{
			throw null;
		}

		private void ModulesInitialized()
		{
			throw null;
		}

		public void OnDestroy()
		{
			throw null;
		}

		public void ShopPackPurchase(IDataEventShopPackPurchase dataEvent)
		{
			throw null;
		}

		private void OnMixSouls(ConfigEnums.ResourceType resourceType, int amount)
		{
			throw null;
		}

		private void OnCardAbilityUpgraded(IDataEventCardAbilityUpgraded dataEventCardAbilityUpgraded)
		{
			throw null;
		}

		private void OnLevelUpEquipmentChanged(IDataLevelUpEquipmentChanged dataLevelUpEquipment)
		{
			throw null;
		}

		private void OnEquipUnEquipEquipmentChanged(IReadOnlyList<IDataModelEquipment> equipEquipment, IReadOnlyList<IDataModelEquipment> unEquipEquipment, string cardId, bool isDestroy, ConfigEnums.EquipUnEquipEquipmentEventSource source)
		{
			throw null;
		}

		private void CraftSoulstone(ConfigEnums.ResourceType resourceType, int amount)
		{
			throw null;
		}

		private void SkillsUpgrade(IDataEventCardAbilityUpgraded dataEventCardAbilityUpgraded)
		{
			throw null;
		}

		private void EquipmentLevelUp(IDataLevelUpEquipmentChanged dataLevelUpEquipment, EUpgradeOption type)
		{
			throw null;
		}

		private void EquipCard(IDataModelEquipment equipEquipment, IDeckCard card, ConfigEnums.EquipUnEquipEquipmentEventSource eventSource)
		{
			throw null;
		}

		private void UnEquipCard(IDataModelEquipment equipEquipment, IDeckCard card, bool isDestroy, ConfigEnums.EquipUnEquipEquipmentEventSource eventSource)
		{
			throw null;
		}

		private JObject GetEquipmentStats(IDataModelEquipment equipEquipment)
		{
			throw null;
		}

		public void EquipmentDrop(IDataModelEquipment equipEquipment, SourceData source)
		{
			throw null;
		}

		private void OnCardAscension(IDataEventCardAscension dataEventCardAscension)
		{
			throw null;
		}

		private void OnCardLevelUp(IDataEventCardLevelUp dataEventCardLevelUp)
		{
			throw null;
		}

		private void OnCardEvolve(IDataEventCardEvolve eventCardEvolve)
		{
			throw null;
		}

		private void OnCardConvert(IDataEventCardConvert eventCardConvert)
		{
			throw null;
		}

		private void OnCardFuse(IEventBase eventBase)
		{
			throw null;
		}

		private void CardAscention(string cardNew, IDeckCard oldCard)
		{
			throw null;
		}

		private List<IDataAnalyticsEventCustom> GetAnalyticsDate(ref List<IDataAnalyticsEventCustom> events)
		{
			throw null;
		}

		private double GetPlayerSelectedDeckPowerDouble()
		{
			throw null;
		}

		private int GetPlayerSelectedDeckPowerInt()
		{
			throw null;
		}

		private static bool IsBattleItemAnalyticsResource(AnalyticsCurrency inCurrency)
		{
			throw null;
		}

		private static void SoftIncome(ref IDataAnalyticsEventCustom analyticsEvent)
		{
			throw null;
		}

		private static void HardIncome(ref IDataAnalyticsEventCustom analyticsEvent)
		{
			throw null;
		}

		private static void SoftOutcome(ref IDataAnalyticsEventCustom analyticsEvent)
		{
			throw null;
		}

		private static void HardOutcome(ref IDataAnalyticsEventCustom analyticsEvent)
		{
			throw null;
		}

		public void EventStart(string eventName, float aiLevel, double levelShift)
		{
			throw null;
		}

		public void EventWin(string eventName, float aiLevel, double levelShift)
		{
			throw null;
		}

		public void EventExit(string eventName, float aiLevel, double levelShift, string exitReason)
		{
			throw null;
		}

		private Dictionary<string, object> CreateDungeonEventExtra2Data(string eventName, float aiLevel, BattleEventType battleEventType, out int battle)
		{
			throw null;
		}

		public void AvatarChangeTap(int oldAvatarIndex, int newAvatarIndex)
		{
			throw null;
		}

		public void TapUI(string name)
		{
			throw null;
		}

		public void TapUI(string name, Dictionary<string, object> data)
		{
			throw null;
		}

		public void EquipmentSold(int amoutCoins, List<IDataModelEquipment> dataEquipments)
		{
			throw null;
		}

		public void SummonmenuTap(string summonId)
		{
			throw null;
		}

		public void SummonSkipTap(int shown, int skipped)
		{
			throw null;
		}

		public void Summon(string summonType, int summonCounter, IReadOnlyDictionary<string, int> summonIndexHistory, IReadOnlyList<ISummonItem> summonedItems, string error)
		{
			throw null;
		}

		public void BundlesRequested()
		{
			throw null;
		}

		public void BundlesDownloaded(int group, string bundle)
		{
			throw null;
		}

		public void SettingsTapCustomEvent()
		{
			throw null;
		}

		public void SettingsSoundsCustomEvent(bool isEnable)
		{
			throw null;
		}

		public void SettingsMusicCustomEvent(bool isEnable)
		{
			throw null;
		}

		public void SettingsHapticCustomEvent(bool isEnable)
		{
			throw null;
		}

		public void SettingsNotificationCustomEvent(bool isEnable)
		{
			throw null;
		}

		public void ConsecutiveDays()
		{
			throw null;
		}

		private void DeckChange(string deckId, bool isActive, DeckCardEquipUnEquip state, string cardId, string prevDeckPower)
		{
			throw null;
		}

		public void LogStageStart(float aiLevel)
		{
			throw null;
		}

		public void LogStageWin(int revivesCount, float aiLevel, int stars)
		{
			throw null;
		}

		public void LogStageExit(int revivesCount, float aiLevel, string exitReason)
		{
			throw null;
		}

		private Dictionary<string, object> CreateStageEventExtra2Data(float aiLevel, out int level, out int stage, out int episode, out int difficulty, out int fullLevelNum)
		{
			throw null;
		}

		public void LogCardSlotPurchased(int amount)
		{
			throw null;
		}

		public void LogStaminaFinished()
		{
			throw null;
		}

		public void MarketSlotUnlock(int number)
		{
			throw null;
		}

		public void MarketPurchase(ConfigEnums.ResourceType spendResource, int spendAmount, IDataModelItem buyItems)
		{
			throw null;
		}

		public void MarketRefresh(int secTimer, bool isBuy)
		{
			throw null;
		}

		public void GemsPurchase(int priceInGems, string packId)
		{
			throw null;
		}

		public void GemMineUpgrade(int level)
		{
			throw null;
		}

		public void Fusion(IDataFuseEvent dataFuseEvent)
		{
			throw null;
		}

		public void HeroSuicide(int playerTurns, int autoPlayTurns, BigNumber deckPower, BigNumber deckPowerEnemy, int duration)
		{
			throw null;
		}

		public void XpBoostTurn(bool isEnable)
		{
			throw null;
		}

		public void SkipBattle(int count)
		{
			throw null;
		}

		public void OnLogout(ConfigEnums.LoginSourceType source, IAuthProvider provider)
		{
			throw null;
		}

		public void OnLogin(ConfigEnums.LoginSourceType source, IAuthProvider provider, bool created)
		{
			throw null;
		}

		public void LogCardEvolved(IDeckCard card)
		{
			throw null;
		}

		public void LogCardLevelUp(IDeckCard card, string source)
		{
			throw null;
		}

		public void LogCardSacrificed(IDeckCard card, string target)
		{
			throw null;
		}

		private void CardCollect(IDeckCard card, string source)
		{
			throw null;
		}

		public void ArenaDefenseResult(IDataModelArenaLog data, string listId)
		{
			throw null;
		}

		public void ArenaStart(string listId, bool isEnemyTurn = false)
		{
			throw null;
		}

		public void ArenaWin(string listId, bool isEnemyTurn = false, int cupsDelta = 0)
		{
			throw null;
		}

		public void ArenaExit(string exitReason, string listId, bool isEnemyTurn = false, int cupsDelta = 0)
		{
			throw null;
		}

		private Dictionary<string, object> CreateArenaEventExtra2Data(string listId, bool isEnemyTurn)
		{
			throw null;
		}

		public void LeagueChanged()
		{
			throw null;
		}

		public void ArenaRefresh(int isAutoRefresh, int league, IReadOnlyList<IDataModelArenaPlayer> enemies, string listId, string refreshType)
		{
			throw null;
		}

		private void CollectionEquipmentStats(IReadOnlyList<IDeckCard> collectionCards, string eventName)
		{
			throw null;
		}

		private void EquipmentStats(IReadOnlyCollection<IDataModelEquipment> equipments, string eventName)
		{
			throw null;
		}

		private void DecksStats()
		{
			throw null;
		}

		private Dictionary<string, object> GetDeckStats(List<string> deckIds, ref int notEmptyDecksCount)
		{
			throw null;
		}

		private JObject GetEquipmentStats(IReadOnlyList<IDeckCard> collectionCards, ref int cardsWithEquipmentCount)
		{
			throw null;
		}

		private JObject GetCardsCollectionParameters(IReadOnlyList<IDataModelArenaPlayer> enemies)
		{
			throw null;
		}

		private JObject GetArenaPlayerData(IDataModelArenaPlayer arenaPlayer)
		{
			throw null;
		}

		public void UpgradeFactionStrength(int level, ConfigEnums.FractionType fractionType)
		{
			throw null;
		}

		public void DailyRewardClaimed(int day)
		{
			throw null;
		}

		public void ClaimReward(int id, string type)
		{
			throw null;
		}

		private JObject GetMarketSlotCollection(IReadOnlyList<IDataModelMarketSlot> slots)
		{
			throw null;
		}

		private JObject GetLootCollectionsParams(IReadOnlyList<IDataModelItem> loots)
		{
			throw null;
		}

		public void ClaimActivityReward(int index)
		{
			throw null;
		}

		public void ClaimMissionReward(IConfigMission configMission, IReadOnlyList<IDataModelItem> loot, bool isRewardFromAd)
		{
			throw null;
		}

		public void MissionCompleted(IConfigMission configMission)
		{
			throw null;
		}

		public void ShowPopup(string type, Dictionary<string, object> data)
		{
			throw null;
		}

		public void ShowScreen(ICleanNameProvider window, IReadOnlyList<ICleanNameProvider> openedWindows)
		{
			throw null;
		}

		public void ScreenClose(ICleanNameProvider window, int windowLiveTimeSeconds)
		{
			throw null;
		}

		public void OnScreenClosed(IReadOnlyList<ICleanNameProvider> openedWindows)
		{
			throw null;
		}

		public void PopUpAction(ICleanNameProvider window, string popUpAction)
		{
			throw null;
		}

		public void PopUpAction(string windowName, string popUpAction)
		{
			throw null;
		}

		public void PopUpAction(string windowName, KeyValuePair<string, string> arg)
		{
			throw null;
		}

		public void CheatDetected(AntiCheatState antiCheatState, string reason)
		{
			throw null;
		}

		public void TrackLoaded()
		{
			throw null;
		}

		public void UserSegmentChange(IReadOnlyList<string> segments)
		{
			throw null;
		}

		public void CurrentSegment(string current)
		{
			throw null;
		}

		private JObject GetOpenedWindowParams(IReadOnlyList<ICleanNameProvider> openedWindows)
		{
			throw null;
		}

		public void PopupAttackTypes(bool isBattle)
		{
			throw null;
		}

		public void PopupUnequip(bool isSolo)
		{
			throw null;
		}

		public void PopupSacrificeUnequip()
		{
			throw null;
		}

		public void PopupChapter()
		{
			throw null;
		}

		public void InitiatePayment(decimal inAppPrice, string inAppName, string inAppCurrencyISOCode, string offerId, string placement, string storeId = null)
		{
			throw null;
		}

		public void RealPayment(string paymentId, decimal inAppPrice, string inAppName, string inAppCurrencyISOCode, string offerId, IapTransaction? transaction, string storeId = null)
		{
			throw null;
		}

		public void ValidatePayment(string paymentId, decimal inAppPrice, string inAppName, string inAppCurrencyISOCode, string offerId, IapTransaction? transaction, string storeId = null)
		{
			throw null;
		}

		public void ApplyPaymentItems(string paymentId, decimal inAppPrice, string inAppName, string inAppCurrencyISOCode, string offerId, IapTransaction? transaction, string storeId = null)
		{
			throw null;
		}

		public void ConsumePayment(string paymentId, decimal inAppPrice, string inAppName, string inAppCurrencyISOCode, string offerId, IapTransaction? transaction, string storeId = null)
		{
			throw null;
		}

		public void FailedPayment(string paymentId, decimal inAppPrice, string inAppName, string inAppCurrencyISOCode, string offerId, string error, string message = null, string storeId = null)
		{
			throw null;
		}

		public void LogMissinSkip(string missionName, int difficulty)
		{
			throw null;
		}

		private static string GetOrderId(string receipt)
		{
			throw null;
		}

		public void RankUp(int level)
		{
			throw null;
		}

		public void TutorialStart()
		{
			throw null;
		}

		public void TutorialCompleteMain()
		{
			throw null;
		}

		public void TutorialStartStage(int stage, string tutorialId)
		{
			throw null;
		}

		public void TutorialCompleteStage(int stage, string tutorialId)
		{
			throw null;
		}

		public void TutorialStartStep(int stage, int step, string tutorialId)
		{
			throw null;
		}

		public void TutorialCompleteStep(int stage, int step, string tutorialId)
		{
			throw null;
		}

		public void TutorialStep(int stage, string tutorialId)
		{
			throw null;
		}

		public void LogUITap(string ui)
		{
			throw null;
		}

		private void EventLoose()
		{
			throw null;
		}

		private static string GetMaxStage(int lvl)
		{
			throw null;
		}

		public void CurrencyMovement(IDataAnalyticsEventCustom value, string id)
		{
			throw null;
		}

		private void UpdatePlayerProgressTracking()
		{
			throw null;
		}

		public void GenerageGameHash()
		{
			throw null;
		}

		public void Click(string name)
		{
			throw null;
		}

		private string GerenateGameHash()
		{
			throw null;
		}

		private string GerenateCurrencyMoveHash(string source)
		{
			throw null;
		}

		private JObject GetCardsCollectionParameters(IReadOnlyList<IDeckCard> collection, bool isAddSkills = false, bool isAddEquipment = false)
		{
			throw null;
		}

		public JObject GetCardStats(IDeckCard card, bool isAddSkills = false, bool isAddEquipment = false)
		{
			throw null;
		}

		private int GetCardSetCount(IDeckCard card)
		{
			throw null;
		}

		private JObject GetCardSkillsObject(IDeckCard card)
		{
			throw null;
		}

		private JObject GetEquipmentsObject(IDeckCard card)
		{
			throw null;
		}

		private JObject GetEmptyEquipmentSlot(IDeckCard card, EquipmentSlot slot)
		{
			throw null;
		}

		private JObject GetEquipmentObject(IDataModelEquipment equipment)
		{
			throw null;
		}

		private JObject GetEquipmentStatsObject(IReadOnlyList<IDataModelEquipmentAttribute> equipmentAttributes)
		{
			throw null;
		}

		public void SendBattleLog(ConfigEnums.GameMode mode, string placeId, string levelId, BattleResult battleResult, Dictionary<string, object> battleLog)
		{
			throw null;
		}

		public void SendBattleInfo(Dictionary<string, object> battleInfo)
		{
			throw null;
		}

		public void CollectionLimitReached(bool isOverflowUnitsSlots, bool isOverflowHeroSlots)
		{
			throw null;
		}

		private int FindCardsInLettersByType(ConfigEnums.GameItemType cardType)
		{
			throw null;
		}

		private void LogCollectionLimitReached(ConfigEnums.CardTypes cardType, int totalCardsCount, int poolCardsCount)
		{
			throw null;
		}

		public void SetPlayerId(string playerId)
		{
			throw null;
		}

		public void AutoPlayPower(bool autoPlayEnable)
		{
			throw null;
		}

		public void AutoPlayMode(int speed)
		{
			throw null;
		}

		private void CheckStaminaIsFinished()
		{
			throw null;
		}

		private void CheckAddedCards(List<IDataAnalyticsEventCustom> events)
		{
			throw null;
		}

		private void LogSummon(List<IDeckCard> cards, string source)
		{
			throw null;
		}

		private void CheckDeckChanged(List<IDataAnalyticsEventCustom> events)
		{
			throw null;
		}

		public void LiveopsEnd(List<ISummonLiveOpsAnalytics> analyticsList)
		{
			throw null;
		}

		public void ShardsIncome(IFragmentSummonLoot loot, SourceData source)
		{
			throw null;
		}

		public void ShardsOutcome(IFragmentSummonLoot loot, SourceData source)
		{
			throw null;
		}

		public void MailNew(IDataModelLetter mail, SourceData source)
		{
			throw null;
		}

		public void MailRead(IDataModelLetter mail, SourceData source)
		{
			throw null;
		}

		public void MailClaim(IDataModelLetter mail, SourceData source)
		{
			throw null;
		}

		public void AvailableMails()
		{
			throw null;
		}

		private string GetMailId(IDataModelLetter mail)
		{
			throw null;
		}

		private Dictionary<string, object> GetMailExtraData(IDataModelLetter mail, SourceData source)
		{
			throw null;
		}

		public void LiveOpsGetPoints(int count, string id)
		{
			throw null;
		}

		public void LiveOpsNewTier(int tier, string id)
		{
			throw null;
		}

		public void LiveOpsGetLoot(string id, int tier, List<IDataModelItem> loot)
		{
			throw null;
		}

		public void RateUsShow()
		{
			throw null;
		}

		public void EquipmentOfferPick(ConfigEnums.FractionType fractionType, EquipmentAttributeType attributeType)
		{
			throw null;
		}

		public void SkipBattleStart(int countFights, bool continueMaxLvl, bool continueLose, bool useGems, IReadOnlyList<int> ranks)
		{
			throw null;
		}

		public void SkipBattleEnd(int countFights, int factFights, int staminaUsed)
		{
			throw null;
		}

		public void GoldenPassActivation()
		{
			throw null;
		}

		public void GoldenPassCheck(bool isSubscribed, bool isExpired, bool isCancelled, bool isFreeTrial, bool isAutoRenewing)
		{
			throw null;
		}

		public void CardMissed(List<IDataModelItem> lostCards)
		{
			throw null;
		}

		private void CheckDropEquipment(List<IDataAnalyticsEventCustom> events)
		{
			throw null;
		}

		private void CheckIsFragmentSummon(List<IDataAnalyticsEventCustom> events)
		{
			throw null;
		}

		public bool ProcessDataLogicAnalytics(List<IDataAnalyticsEventCustom> events)
		{
			throw null;
		}

		public void AutoEquipDeck(string deckId, ConfigEnums.DeckType deckType, IReadOnlyList<IDeckCard> cardsBefore, IReadOnlyList<IDeckCard> cardsAfter)
		{
			throw null;
		}

		public void UndoAutoEquipDeck(string deckId, ConfigEnums.DeckType deckType, IReadOnlyList<IDeckCard> cardsBefore, IReadOnlyList<IDeckCard> cardsAfter)
		{
			throw null;
		}

		private Dictionary<string, object> GetAutoEquipDeckExtra1(IReadOnlyList<IDeckCard> cards)
		{
			throw null;
		}

		private Dictionary<string, object> GetAutoEquipDeckExtra2(string deckId, ConfigEnums.DeckType deckType, IReadOnlyList<IDeckCard> cardsBefore, IReadOnlyList<IDeckCard> cardsAfter)
		{
			throw null;
		}

		private string GetDeckType(ConfigEnums.DeckType deckType)
		{
			throw null;
		}

		public void AutoEquipCard(IDeckCard card, double powerBefore, ConfigEnums.EquipUnEquipEquipmentEventSource eventSource)
		{
			throw null;
		}

		public void UndoAutoEquip(IDeckCard card, double powerBefore, ConfigEnums.EquipUnEquipEquipmentEventSource eventSource)
		{
			throw null;
		}

		private Dictionary<string, object> GetAutoEquipExtra2(IDeckCard card, double powerBefore, ConfigEnums.EquipUnEquipEquipmentEventSource eventSource)
		{
			throw null;
		}

		public void PlayerNameChanged(string oldName, string newName)
		{
			throw null;
		}

		public void CardFoil(IDataModelCard cardModel, bool isMigration, string source, int foilCardsCount)
		{
			throw null;
		}

		public void EventWindowOpen(string eventId, ConfigEnums.LiveOpsEventType eventType)
		{
			throw null;
		}

		public void EventsStatusInfo(string eventId)
		{
			throw null;
		}

		public void EventsTap()
		{
			throw null;
		}

		public void EventParticipationWarning(string eventId, LiveOpsLockStatus lockStatus)
		{
			throw null;
		}

		public void EventPointsIncome(string eventId, int pointsCount, SourceData source)
		{
			throw null;
		}

		public void MinigameUnlocked()
		{
			throw null;
		}

		public void TapOnMinigame()
		{
			throw null;
		}

		public void MinigameStart(MiniGameMode mode)
		{
			throw null;
		}

		public void MinigameWin(IMinigameLogs minigameLogs)
		{
			throw null;
		}

		public void MinigameFail(IMinigameLogs minigameLogs)
		{
			throw null;
		}

		public void MinigameFailTap(bool isReplay)
		{
			throw null;
		}

		public void MinigameExit(IMinigameLogs minigameLogs)
		{
			throw null;
		}

		private int GetMigigamePuzzleStars()
		{
			throw null;
		}

		public void LeaderboardRefresh(string eventId, int position)
		{
			throw null;
		}

		public void ClaimTournamentReward(string eventId, IReadOnlyList<IDataModelItem> loot)
		{
			throw null;
		}

		public void TournamentFinished(string eventId, int position, int points)
		{
			throw null;
		}

		private JObject CreateEventsInfo()
		{
			throw null;
		}

		public void InterstitialOffer(string place)
		{
			throw null;
		}

		public void ClaimRewardedVideoLoot(IReadOnlyList<IDataModelItem> rewards, string lootTag)
		{
			throw null;
		}

		private JObject CreateRewardedVideoLootInfo(IReadOnlyList<IDataModelItem> rewards)
		{
			throw null;
		}

		private List<IDataModelItem> UnpackLootPackage(IReadOnlyList<IDataModelItem> loot)
		{
			throw null;
		}

		public void ClaimRewardedVideoStamina(int refillAmount)
		{
			throw null;
		}

		public void RewardedVideoAvailableBattleFinished(string placement, string lootTag)
		{
			throw null;
		}

		public void RewardedVideoAvailablePreBattle()
		{
			throw null;
		}

		public void RewardedVideoAvailableSummon(bool isResultSummon)
		{
			throw null;
		}

		public void RewardedVideoAvailebleClaimQuestLoot()
		{
			throw null;
		}

		public void RewardedVideoAvailableRedeal()
		{
			throw null;
		}

		public void RewardedVideoAvailable(string placement)
		{
			throw null;
		}

		private void RewardedOffer(string place)
		{
			throw null;
		}

		public void ClaimArenaDailyMilestoneReward(int lostBattles, int milestoneTire, bool isAutoCollect)
		{
			throw null;
		}

		public void ArenaSeasonComplete(DataTypes.Leagues oldLeague, DataTypes.Leagues newLeague, int oldCups, int newCups, bool isChest, string leagueSeasonChestId, int position)
		{
			throw null;
		}

		public void ArenaSeasonStarted(DataTypes.Leagues league, int cups, string leagueSeasonChestId)
		{
			throw null;
		}

		public void ArenaChestClaim(DataTypes.Leagues league, IReadOnlyList<IDataModelItem> loot, bool isAutoClaim, int crystalLeagueRewardPosition)
		{
			throw null;
		}

		public void LogPushNotificationReceived(string data)
		{
			throw null;
		}

		public void LogPushNotificationSend(string data)
		{
			throw null;
		}

		public void LogPushNotificationOpen(string data)
		{
			throw null;
		}

		public void TimerAcceleration(IDataEventTimeReduced data)
		{
			throw null;
		}

		public void BattleChangedXpCard(IDeckCard card, string source, int gainedCardExp, bool isBattleWin)
		{
			throw null;
		}

		public void BrewChangedXpCard(IDeckCard card, int gainedCardExp, IReadOnlyDictionary<ConfigEnums.ResourceType, (int, int)> resourceSpendDict)
		{
			throw null;
		}

		public void CardChangedXpCard(IDeckCard card, int gainedCardExp, IReadOnlyDictionary<IDeckCard, int> cardSpendDict)
		{
			throw null;
		}

		public void PitLevelUpAvailable(IDeckCard card, int expDiff, int currentExp, int slotIndex, int slotLevel, int timeToLevelUp)
		{
			throw null;
		}

		public void PitSlotUpgrade(int slotId, int level)
		{
			throw null;
		}

		public void PitCardEquipUnequip(IDeckCard card, int slotIndex, int slotLevel, int timeToLevelUp, bool isEquip, int timeFromPrevious)
		{
			throw null;
		}

		public void PitChangedXpCard(IDeckCard card, int gainedCardExp, int slotIndex, int slotLevel, int timeToLevelUp, int timeFromPrevious, bool isLevelUp)
		{
			throw null;
		}

		private JObject CreateBrewChangedCardXpInfo(IReadOnlyDictionary<ConfigEnums.ResourceType, (int, int)> resourceSpendDict)
		{
			throw null;
		}

		private JObject CreateCardChangedCardXpInfo(IReadOnlyDictionary<IDeckCard, int> cardSpendDict)
		{
			throw null;
		}

		public void TapOnButton(ICleanNameProvider window, string buttonName)
		{
			throw null;
		}

		public void TapOnButton(string screenId, string buttonName)
		{
			throw null;
		}

		public void LogConfigUpdate(bool isReady, int configIDFrom, int configIDTo)
		{
			throw null;
		}

		public void SetCustomValue(string key, string value)
		{
			throw null;
		}

		public void LanguageChanged(string oldLanguage, string newLanguage)
		{
			throw null;
		}

		public void DeviceIdSwap(string deviceIdInUse, string realDeviceId)
		{
			throw null;
		}

		public void LinkDeviceId(string userId, string authToken, string deviceId, bool linkResult)
		{
			throw null;
		}

		public ITransactionTracer StartTrackingExecutionTime(string stepName)
		{
			throw null;
		}

		public void TrackExecutionTime(string stepName, float stepDuration)
		{
			throw null;
		}

		public void RewardedVideoSkip(string placement)
		{
			throw null;
		}

		public void WheelOfFortuneSpin(IDataEventWheelOfFortuneSpin data, AnalyticsCurrency currency)
		{
			throw null;
		}

		public void PiggyBankCompleted()
		{
			throw null;
		}

		public void SendBuildNumberChanged(int buildNumber, int platform)
		{
			throw null;
		}

		public void SendEnvironmentChanged(int environmentIndex, string environment, int platform)
		{
			throw null;
		}

		public void LuckyBoardShow(string luckyBoardGuid, string luckyBoardId)
		{
			throw null;
		}

		public void LuckyBoardSpin(string luckyBoardGuid, string luckyBoardId, IReadOnlyList<IGameItemWeight> items, int rewardId, bool isFreeSpin, int counter)
		{
			throw null;
		}

		public void OfferwallAction(string actionName)
		{
			throw null;
		}

		public void OfferwallRevenue(int cents, string offerwallId)
		{
			throw null;
		}

		public void ClaimCodexReward(IDataAnalyticsEventCustom value, string source, string source_class)
		{
			throw null;
		}

		public void BattlePassExpIncome(string battlePassId, int expCount, SourceData source)
		{
			throw null;
		}

		public void BattlePassLevelUp()
		{
			throw null;
		}

		public void BattlePassStats()
		{
			throw null;
		}

		public void BattlePassChestUnlock(IGameRandom random)
		{
			throw null;
		}

		public void BattlePassChestClaim(int level, IReadOnlyList<IDataModelItem> reward)
		{
			throw null;
		}

		public void BattlePassTournamentWindowOpen(IDataModelLiveOps tournamentData, IConfigLiveOpsEvent tournamentConfig)
		{
			throw null;
		}

		public void RequestSend(string requestId, long time)
		{
			throw null;
		}

		public void RequestComplete(string requestId, long time, bool isSuccess)
		{
			throw null;
		}

		public void ProgressionOfferStats(IReadOnlyList<IDataOfferActive> offers)
		{
			throw null;
		}

		public void LogSubscriptionsInfo(string activeSubscription, string[] subscriptionsNetwork, string networkError)
		{
			throw null;
		}

		private void GrowthFundRewardUnlock(IConfigMission configMission)
		{
			throw null;
		}

		public void TempleRaidingUpdate(IDataEventTempleRaiding data)
		{
			throw null;
		}

		public void SetOverrideAnalytics(int abGroup)
		{
			throw null;
		}

		public void LogAbTest(int abTest)
		{
			throw null;
		}

		public void LogRemoteConfigUpdate(int updateTime, int variation)
		{
			throw null;
		}

		public void LogOperation(string operationId, IReadOnlyDictionary<string, long> operationValues)
		{
			throw null;
		}

		private void GrowthFundRewardClaim(IConfigMission configMission)
		{
			throw null;
		}

		private void AddGrowthFundExtraData(IConfigMission configMission, Dictionary<string, object> data)
		{
			throw null;
		}

		private void OnAddActiveOffer(IEventBase eventBase)
		{
			throw null;
		}

		public void TriggerOffer(IOfferConfig config)
		{
			throw null;
		}

		public void FoilLevelPurchase(IDataEventCardFoilLevelPurchased data)
		{
			throw null;
		}

		public void CardFoilUndo(IDataEventCardFoilReset data)
		{
			throw null;
		}

		public void UpgradeClassStrength(IDataEventTownHallCardClassUpgraded dataEvent)
		{
			throw null;
		}

		public void UpgradeCardMaxLevel()
		{
			throw null;
		}

		public void UpgradeCardClassLevel(IDataEventCardTraitify data)
		{
			throw null;
		}

		public void ShowAdReward(string place, bool isSuccess, float time)
		{
			throw null;
		}

		public void TrophyRoadRewardStatusChanged(string trophyRoadId, IDataModelMission modelMission)
		{
			throw null;
		}

		public void DeepLink(ICleanNameProvider baseWindow)
		{
			throw null;
		}

		public void PurchaseTap(string productId, string offerId = null)
		{
			throw null;
		}

		public void PaymentScreenOpen(string productId, string source)
		{
			throw null;
		}

		public void PaymentTypeSelected(string productId, string paymentType, string source)
		{
			throw null;
		}

		public void CollectionsFetch(Dictionary<string, ulong> remote, Dictionary<string, ulong> local)
		{
			throw null;
		}

		public void CollectionsSync(Dictionary<string, ulong> collection, bool isOk)
		{
			throw null;
		}

		private string GetAbilityStatsTypeString(ConfigEnums.AbilityStatsType type)
		{
			throw null;
		}

		private string GetRarityTypeString(ConfigEnums.RarityType type)
		{
			throw null;
		}

		private JObject GetCardSkinsObject(IDeckCard card)
		{
			throw null;
		}

		private JObject GetCurrenciesObject(IReadOnlyDictionary<ConfigEnums.ResourceType, int> currencies)
		{
			throw null;
		}

		public void SkinObtain(IDataEventCardSkinAdded data)
		{
			throw null;
		}

		public void SkinUpgrade(IDataEventCardSkinUpgraded data)
		{
			throw null;
		}

		public void SkinAssign(IDataEventCardSkinAssigned data)
		{
			throw null;
		}

		public void SkinReset(IDataEventCardSkinReset data)
		{
			throw null;
		}

		public void SkinViewChange(IDataEventCardSkinSelected data)
		{
			throw null;
		}

		private void ErrorModuleConstructor()
		{
			throw null;
		}

		public void LogWaringWithDescription(string message, string description, Exception exception, string[] tags)
		{
			throw null;
		}

		public void LogNetworkErrorWithDescription(string message, string description, Exception exception, string[] tags)
		{
			throw null;
		}

		public void LogServerScriptError(string message, string description, Exception exception, string[] tags)
		{
			throw null;
		}

		public void LogErrorWithDescription(string message, string description, Exception exception, string[] tags)
		{
			throw null;
		}

		public void LogErrorSayKitValidate(InAppError error)
		{
			throw null;
		}

		private static void WaitLogsToWriteAndReportToCrashlytics(string message)
		{
			throw null;
		}

		private void WaitLogsToWriteAndReportToCrashlytics(Exception exception)
		{
			throw null;
		}

		private string LogToAnalytics(string eventName, string eventMessage, string eventDescription, Exception e, string[] eventTags)
		{
			throw null;
		}

		private static string GetBundleName()
		{
			throw null;
		}

		private static string GetServerVersion()
		{
			throw null;
		}

		private static string GetOpenedWindows()
		{
			throw null;
		}

		private static string GetDataInformation()
		{
			throw null;
		}

		public void GodsCollectionStats()
		{
			throw null;
		}

		private JObject GetGodCardsCollectionParameters(IReadOnlyList<IDeckCard> collection)
		{
			throw null;
		}

		private JObject GetGodCardStats(IDeckCard card)
		{
			throw null;
		}

		private JObject GetGodsDecksCollectionParameters()
		{
			throw null;
		}

		public void GodsDeckCreate(string deckId)
		{
			throw null;
		}

		public void GodCardCollect(IDataEventGodsCardCollected data)
		{
			throw null;
		}

		public void GodCardLevelUp(string cardName)
		{
			throw null;
		}

		public void GodCardPromotion(string cardName)
		{
			throw null;
		}

		private void GodCardStarCompleted(IDeckCard card)
		{
			throw null;
		}

		public void GuildCreate(NetworkGuildInfo guildInfo)
		{
			throw null;
		}

		public void GuildStats(NetworkGuildInfo guildInfo, GuildChangeStatsType guildChangeType, string exceptUser = null)
		{
			throw null;
		}

		public void GuildChange(NetworkGuildInfo guildInfo, string name, string description, string avatarUrl, bool isOpen, int minRank, string language, bool isDescriptionChanged, bool isIconChanged, bool isIntroTypeChanged, bool isLanguageChanged, bool isMinRankChanged, bool isNameChanged)
		{
			throw null;
		}

		public void GuildSearch(string inputText, int introType, string language, bool isUseFilters, IReadOnlyList<NetworkGuildInfo> guilds)
		{
			throw null;
		}

		public void GuildChangeRoleType(NetworkGuildInfo guildInfo, string userId, GuildRole roleOld, GuildRole roleNew)
		{
			throw null;
		}

		public void GuildJoin(NetworkGuildInfo guildInfo, GuildJoinType guildJoinType)
		{
			throw null;
		}

		public void GuildLeave(NetworkGuildInfo guildInfo, GuildRole role)
		{
			throw null;
		}

		public void GuildKick(NetworkGuildInfo guildInfo, string userId)
		{
			throw null;
		}

		public void GuildRequestJoin(NetworkGuildInfo guildInfo)
		{
			throw null;
		}

		public void GuildRequestJoinReply(NetworkGuildInfo guildInfo, bool isReject)
		{
			throw null;
		}

		public void GuildFragmentsHelpRequest(NetworkGuildInfo guildInfo, int requestCount, string messageId, string cardId)
		{
			throw null;
		}

		public void GuildFragmentsHelpRequestDonate(NetworkGuildInfo guildInfo, int sendCount, int leftCount, string messageId, string cardId)
		{
			throw null;
		}

		public void GuildMessage(NetworkGuildInfo guildInfo, int sentMessagesCount)
		{
			throw null;
		}

		public void GuildUpdateAnnouncement(NetworkGuildInfo guildInfo)
		{
			throw null;
		}

		public void GuildXpIncome(NetworkGuildInfo guildInfo, int addExp, SourceData source)
		{
			throw null;
		}

		public void GuildLevelUp(NetworkGuildInfo guildInfo)
		{
			throw null;
		}

		public void GuildQuestCompleted(IConfigMission configMission)
		{
			throw null;
		}

		public void ClaimGuildQuestReward(string questId, IReadOnlyList<IDataModelItem> rewards)
		{
			throw null;
		}

		public void GuildShopRefresh(GuildShopChangedType guildShopChangedType)
		{
			throw null;
		}

		public void GuildShopPurchase(IDataEventGuildShopItemPurchased dataEvent)
		{
			throw null;
		}

		public void ClaimGuildBossReward(IDataEventGuildBossChestClaimed dataEvent)
		{
			throw null;
		}

		public void GuildBossStart(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty configGuildBossDifficulty)
		{
			throw null;
		}

		public void GuildBossWin(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty configGuildBossDifficulty, long damage)
		{
			throw null;
		}

		public void GuildBossExit(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty configGuildBossDifficulty, long damage)
		{
			throw null;
		}

		public void GuildBossDifficultyUnlocked(IDataEventGuildBossDifficultyUnlocked dataEvent)
		{
			throw null;
		}

		public void GuildBossChestUnlocked(IDataEventGuildBossChestUnlocked dataEvent)
		{
			throw null;
		}

		public void BattleLogGuildBoss(BattleResult battleResult, Dictionary<string, object> battleLog, IConfigGuildBossDifficulty configGuildBossDifficulty)
		{
			throw null;
		}

		public void GuildChangeChampionStatus(bool isActiveChampion, int championsCount, NetworkGuildWarChampion selectedChampion)
		{
			throw null;
		}

		public void GuildLoseChampionStatus(NetworkGuildInfo guildInfo, GuildRole role, GuildLoseChampionStatusType reason)
		{
			throw null;
		}

		public void ClaimGuildWarsReward(IDataEventGuildWarRewardClaimed eventData)
		{
			throw null;
		}

		private void GuildWarsPointsIncome(int addPoints, string source, string warId)
		{
			throw null;
		}

		public void GuildWarsSeasonComplete()
		{
			throw null;
		}

		public void GuildWarsOffenseDeck(string vsGuildId, ConfigEnums.GuildWarPosition warPosition, int slotIndex, bool isGods)
		{
			throw null;
		}

		private string GetDeckCategory(bool isGods)
		{
			throw null;
		}

		public void GuildWarsDefenseDeck(ConfigEnums.GuildWarPosition warPosition, int slotIndex, int deckIndex, bool isRemove, bool isGods)
		{
			throw null;
		}

		private JArray GetGuildWarDefenceDecksPower(int deckIndex, bool isRemove)
		{
			throw null;
		}

		private void GuildWarsDeckChange(string cardId, string deckId, string balance, string prevDeckPower)
		{
			throw null;
		}

		private JArray GetGuildWarDefenceDecksPower()
		{
			throw null;
		}

		private void GuildWarsDecksStats(bool isDefense)
		{
			throw null;
		}

		public void GuildWarsFightStart(NetworkGuildWarChampion vsChampion, int rawPosition, double vsDeckpower, int aliveCards, bool isGods)
		{
			throw null;
		}

		public void GuildWarsFightWin(NetworkGuildWarAction action, int cardsCount, double vsDeckpower, bool isGods)
		{
			throw null;
		}

		public void GuildWarsFightExit(NetworkGuildWarAction action, int cardsCount, int aliveCardsCount, double vsDeckpower, bool isLeave, bool isGods)
		{
			throw null;
		}

		public void GuildWarsFightEmptySlot(List<NetworkGuildWarAction> actions)
		{
			throw null;
		}

		private JObject GetGuildBannerTypeObject(NetworkGuildInfo guildInfo)
		{
			throw null;
		}

		private JObject GetGuildBannerTypeObject(string avatarUrl)
		{
			throw null;
		}

		private JArray GetFoundGuildsList(IReadOnlyList<NetworkGuildInfo> guilds)
		{
			throw null;
		}

		private JObject CreateRewardListInfo(IReadOnlyList<IDataModelItem> rewards)
		{
			throw null;
		}

		private JObject CreateGuildShopListStatsInfo(int guildLevel)
		{
			throw null;
		}

		private string GetGuildBossChestsInfo(ConfigEnums.GuildBossType bossType, ConfigEnums.GuildBossDifficulty bossDifficulty)
		{
			throw null;
		}

		private Dictionary<string, object> GetGuildBossBattleExtra2(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty configGuildBossDifficulty, NetworkGuildInfo guildInfo, int currentBossDamage)
		{
			throw null;
		}

		private Dictionary<string, object> GetGuildBattleExtra1()
		{
			throw null;
		}

		private JArray CreateGuildUsersDeckPowerInfo(IReadOnlyList<NetworkUserInfo> users)
		{
			throw null;
		}

		private int GetDayNum()
		{
			throw null;
		}

		private int IsActiveWar()
		{
			throw null;
		}

		private int GuildChampions()
		{
			throw null;
		}

		private double GetSelectedDeckPower(ConfigEnums.DeckType deckType)
		{
			throw null;
		}

		private JArray GetGuildWarDecksPower(bool isDefense)
		{
			throw null;
		}

		private (JObject, double) GetGuildWarDeckStats(bool isDefense, bool isGods)
		{
			throw null;
		}

		private int GetGuildWarDeckNumber(bool isDefense)
		{
			throw null;
		}

		private int GetPlayerStatisticValue(string statisticKey)
		{
			throw null;
		}

		private int GetGuildWarBattleTryNumber()
		{
			throw null;
		}

		private string GetGuildWarId()
		{
			throw null;
		}

		private void CheckAnalyticEvent(string eventName, int param1 = 0, int param2 = 0, int param3 = 0, Dictionary<string, object> extra1 = null, Dictionary<string, object> extra2 = null)
		{
			throw null;
		}

		static AnalyticsModule()
		{
			throw null;
		}

		private void <ErrorModuleConstructor>b__350_0(string message, string trace, LogType type)
		{
			throw null;
		}

		internal static UniTaskVoid <WaitLogsToWriteAndReportToCrashlytics>g__AsyncWaitAndThenSend|356_0(string sendMessage)
		{
			throw null;
		}

		internal static UniTaskVoid <WaitLogsToWriteAndReportToCrashlytics>g__AsyncWaitAndThenSend|357_0(Exception sendException)
		{
			throw null;
		}

		private bool <GuildMessage>b__384_0(NetworkUserInfo u)
		{
			throw null;
		}

		private bool <GuildUpdateAnnouncement>b__385_0(NetworkUserInfo u)
		{
			throw null;
		}
	}
	internal static class AnalyticsUtils
	{
		public static JObject RewardData(string resourceName, int amount)
		{
			throw null;
		}
	}
	public class SayKitAnalytics : IAnalyticService
	{
		public bool Initialized
		{
			get
			{
				throw null;
			}
		}

		public int ArenaCount
		{
			get
			{
				throw null;
			}
		}

		public SayKitAnalytics()
		{
			throw null;
		}

		public void SetPlayerId(string playerId)
		{
			throw null;
		}

		public void ArenaStart()
		{
			throw null;
		}

		public void CompanyStart(int stage)
		{
			throw null;
		}

		public void EventStart(int number)
		{
			throw null;
		}

		public void TowerStart(int startFloor)
		{
			throw null;
		}

		public void CompanyComplete(int stage)
		{
			throw null;
		}

		public void ArenaComplete()
		{
			throw null;
		}

		public void EventComplete(int number)
		{
			throw null;
		}

		public void TowerComplete(int startFloor)
		{
			throw null;
		}

		public void CompanyFailed(int stage)
		{
			throw null;
		}

		public void ArenaFailed()
		{
			throw null;
		}

		public void EventFailed(int number)
		{
			throw null;
		}

		public void TowerFailed(int startFloor)
		{
			throw null;
		}

		private void LevelStart(string tag, int level)
		{
			throw null;
		}

		private void LevelComplete(string tag, int level)
		{
			throw null;
		}

		private void LevelFailed(string tag, int level)
		{
			throw null;
		}

		public void TrackCustomEvent(string key, Dictionary<string, object> eventData)
		{
			throw null;
		}

		public void TrackCustomEvent(string key, string id, Dictionary<string, object> eventData)
		{
			throw null;
		}

		public void SetOverrideAnalytics(int abTestsVersion)
		{
			throw null;
		}

		public void TrackEvent(string eventId, string stringParam1, string stringParam2)
		{
			throw null;
		}

		public void TrackSoftIncome(int amount, int total, string place)
		{
			throw null;
		}

		public void TrackHardIncome(int amount, int total, string place)
		{
			throw null;
		}

		public void TrackSoftOutcome(int amount, int total, string place)
		{
			throw null;
		}

		public void TrackHardOutcome(int amount, int total, string place)
		{
			throw null;
		}

		public void Click(string click)
		{
			throw null;
		}

		public void TrackCustomEvent(string key, int param1, int param2, Dictionary<string, object> extra, Dictionary<string, object> extra2, string tag)
		{
			throw null;
		}

		public void TrackCustomEvent(string key, int param1, int param2, int param3, Dictionary<string, object> extra, Dictionary<string, object> extra2, string tag)
		{
			throw null;
		}

		public void TrackCustomEvent0(string key, int param1, int param2, int param3, string extra, Dictionary<string, object> extra2, string tag)
		{
			throw null;
		}

		public void TrackCustomEventSimple(string key, int param1, int param2, string extra, string extra2, string tag)
		{
			throw null;
		}

		public void LogStartResources(int gems, int coins)
		{
			throw null;
		}

		private void OverrideLevel()
		{
			throw null;
		}

		public void TrackErrorEvent(string name, string condition, string message)
		{
			throw null;
		}

		public void TrackErrorEvent(string name, string message)
		{
			throw null;
		}

		public void TrackApplicationLoaded()
		{
			throw null;
		}

		public void TrackRewardedOffer(string place, string extra = "")
		{
			throw null;
		}

		public void TrackInterstitialOffer(string place, string extra = "")
		{
			throw null;
		}
	}
}
