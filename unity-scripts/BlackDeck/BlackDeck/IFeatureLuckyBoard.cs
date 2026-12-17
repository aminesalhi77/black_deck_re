using System.Collections.Generic;
using System.Threading;
using BlackDeck.Data;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace BlackDeck;

public interface IFeatureLuckyBoard : IFeature
{
	bool IsFreeSpin { get; }

	IReadOnlyList<IGameItemWeight> Items { get; }

	int BestRewardId { get; }

	void Triggered(string groupId);

	UniTask TryShowLuckyBord(CancellationToken token);

	UniTask<DataRequestLuckyBoardSpinResult> ApplyLoot(int rewardId, CancellationToken token);

	UniTask<int> Spin(RectTransform rectTransform, CancellationToken token);
}
