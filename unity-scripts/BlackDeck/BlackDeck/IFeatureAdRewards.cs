using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace BlackDeck;

public interface IFeatureAdRewards : IFeature
{
	event Action<IReadOnlyList<IDataModelItem>, IReadOnlyList<IDataModelItem>> OnBattleRewardShowed;

	event Action<int> OnNotEnoughShowed;

	event Action OnSummonShowed;

	event Action<bool> OnAdVideoAfterShowed;

	bool IsQuestVideo();

	void ShowQuestVideo(RectTransform rectTransform, string missionId);

	bool IsLuckyBoardVideoAvailable();

	bool IsEliteFreeChipTimerVideoAvailable();

	bool IsSparringPitTimerVideoAvailable();

	bool IsTowerStaminaTimerVideoAvailable();

	bool IsActivityRewardsTimerVideoAvailable();

	bool IsShopItemVideoAvailable(string packId);

	bool IsTempleRaidingVideoAvailable();

	int GetTempleRaidingVideoCount();

	int GetEliteFreeChipTimerVideoCount();

	int GetSparringPitTimerVideoCount();

	int GetTowerStaminaTimerVideoCount();

	int GetActivityRewardsTimerVideoCount();

	int GetNotEnoughVideoCount(bool isStamina);

	int GetShopItemVideoCount(string packId);

	int GetBattleCardResurrectVideoCount(ConfigEnums.GameMode gameMode);

	TimeSpan GetShopItemVideoNextIn(string packId);

	TimeSpan GetSparringPitTimerReward();

	TimeSpan GetEliteFreeChipTimerReward();

	TimeSpan GetTowerStaminaTimerReward();

	UniTask<bool> ShowEliteFreeChipTimerVideo(RectTransform rectTransform);

	UniTask<bool> ShowSparringPitTimerVideo(int slotIndex, RectTransform rectTransform);

	UniTask<bool> ShowTowerStaminaTimerVideo(RectTransform rectTransform);

	UniTask<bool> ShowActivityRewardsTimerVideo(RectTransform rectTransform);

	UniTask<bool> ShowShopItemVideo(string packId, RectTransform rectTransform);

	UniTask<bool> ShowBattleCardResurrectVideo(ConfigEnums.GameMode gameMode, RectTransform rectTransform);

	UniTask<bool> ShowLuckyBoardVideo(RectTransform rectTransform);

	UniTask<bool> ShowTempleRaidingVideo(RectTransform rectTransform);

	string GetSummonPlace(bool isResultSummon);

	string GetClaimQuestLootPlacement();

	string GetBattleRewardPlace(string place, bool isWin);

	string GetEliteFreeChipPlace();

	string GetSparringPitPlace();

	string GetTreasureTowerPlace();

	string GetActivityRewardsPlace();

	string GetBattleResurrectPlace();

	string GetLuckyBoardPlace();

	string GetBattlePassPlace();

	string GetCampaignReviveCardPlace();

	string GetPlaceNotEnoughResources();

	bool IsBattleRewardVideo(string place, bool isWin);

	bool IsNotEnoughVideo(bool isStamina);

	bool IsSummonVideo(out bool isNotAvailable, bool isResultSummon);

	IReadOnlyList<IConfigAdRewardsBattleRewardLoot> GetBattleRewardLoot(string place, bool isWin);

	IDataModelItem GetBattleReward(IConfigAdRewardsBattleRewardLoot loot, int seed);

	UniTask<bool> ShowBattleRewardVideo(RectTransform rectTransform, IConfigAdRewardsBattleRewardLoot loot, SourceData source);

	void SkipBattleRewardVideo(SourceData source, IConfigAdRewardsBattleRewardLoot loot);

	void ShowNotEnoughVideo(RectTransform rectTransform, bool isStamina);

	int GetNotEnoughRefillAmount(bool isStamina);

	void ShowSummonVideo(RectTransform rectTransform, bool isResultSummon);

	void EnableAdsSkip(bool isEnable);

	bool IsNotEnoughResourcesVideo(out bool isAvailable);

	IReadOnlyList<IConfigAdRewardsBattleRewardLoot> GetNotEnoughResourcesReward();

	bool IsRedealBattleCardsVideo(ConfigEnums.GameMode gameMode);

	void ShowRedealBattleCardsVideo(ConfigEnums.GameMode gameMode, RectTransform rectTransform);

	string GetRedealPlace(ConfigEnums.GameMode gameMode);

	bool IsAdTicketAvailable();

	bool IsAdTicketLock();

	UniTask<bool> ShowBattlePassAdsVideo(RectTransform rectTransform, string battlePassId, int expCount);

	bool IsBattlePassVideoAvailable(string eventId);

	TimeSpan GetNextBattlePassVideo(string eventId);
}
