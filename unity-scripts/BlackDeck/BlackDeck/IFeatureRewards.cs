using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace BlackDeck;

public interface IFeatureRewards : IFeature
{
	int DailyRewardsLineDays { get; }

	int DailyRewardsBlockDays { get; }

	IReadOnlyList<IDataModelRewardDaily> DailyRewards { get; }

	int CurrentDailyRewardDay { get; }

	bool IsAvailableDailyReward { get; }

	IReadOnlyList<IDataModelRewardActivity> ActivityRewards { get; }

	IReadOnlyList<IActivityRewardConfig> ActivityRewardConfigs { get; }

	event Action OnClaimDailyReward;

	event Action OnResetActivityRewards;

	event Action OnActivityRewardReady;

	event Action OnClaimActivityReward;

	event Action OnActivityRewardTimerChanged;

	UniTask<IReadOnlyList<IDataModelItem>> ClaimDailyReward(CancellationToken token);

	DateTime GetActivityRewardsResetTime();

	TimeSpan GetActivityRewardNextTime();

	UniTask<IReadOnlyList<IDataModelItem>> ClaimActivityReward(int index, CancellationToken token);

	UniTask<IReadOnlyList<IDataModelItem>> ClaimActivityRewardNow(int index, CancellationToken token);

	bool IsAvailableActivityReward(int index);

	int GetActivityRewardCount();

	IReadOnlyList<IDataModelItem> MergeRewards(IReadOnlyList<IDataModelItem> rawRewards);

	IReadOnlyList<IDataModelItem> SortRewards(IReadOnlyList<IDataModelItem> rawRewards);

	IReadOnlyList<IDataModelItem> GenerateLoot(IReadOnlyList<IDataLootConfig> configs);

	IReadOnlyList<IDataModelItem> RemoveDisableInterstitialAds(IReadOnlyList<IDataModelItem> rewards);

	IReadOnlyList<IDataModelItem> GetRewardRankUp(int rank);
}
