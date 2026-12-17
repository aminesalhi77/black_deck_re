using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace BlackDeck;

public interface IFeatureTrophyRoad : IFeature
{
	event Action<string> OnScoreChanged;

	void OpenWindow(string trophyRoadId, Action? onInfoButtonClick, Action? onShopButtonClick, IConfigLiveOpsEvent? shopEventConfig);

	void ShowBonusRewardPopUp(string trophyRoadId);

	void ShowTransitionPopUp(string trophyRoadId);

	void ShowCollectedPopUp(string trophyRoadId, RectTransform rectTransform);

	void ShowLootPopUp(string trophyRoadId, IDataModelItem loot, int index);

	bool IsCompleted(string trophyRoadId);

	float GetEventProgress(string trophyRoadId);

	IDataModelMission GetNextRewardMission(string trophyRoadId);

	int GetNextLevel(string trophyRoadId);

	List<IConfigLiveOpsEvent> GetAllTrophyRoadConfigs();

	IReadOnlyList<IDataModelMission> GetRewardMissions(string trophyRoadId);

	int GetRewardLevel(string trophyRoadId, string rewardId);

	int GetBonusRewardsCount(string trophyRoadId);

	List<IDataModelMission> GetUncompletedSpecialRewardMissions(string trophyRoadId);

	UniTask ClaimBonusRewards(string trophyRoadId, CancellationToken token);

	UniTask ClaimReward(IDataModelMission reward, CancellationToken token);

	string GetLastTimeText(string trophyRoadId);

	string GetAlternativeTimeText(string trophyRoadId);

	int GetHoursToEnd(string trophyRoadId);

	string GetTrophyRoadBySoftCurrency(string softCurrencyId);

	int GetAlertCount(string trophyRoadId);
}
