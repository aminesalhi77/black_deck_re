namespace BlackDeck.Analytics;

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
}
