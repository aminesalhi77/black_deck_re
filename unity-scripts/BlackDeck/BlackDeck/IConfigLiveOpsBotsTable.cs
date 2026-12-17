using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck;

public interface IConfigLiveOpsBotsTable
{
	int StartBotsPointsValue { get; }

	Vector2 StartValueCorrection { get; }

	Vector2 ScreenOpenCorrection { get; }

	float GroupFillingStartPercent { get; }

	int GroupFillingTime { get; }

	int LeaderBoardRefreshTime { get; }

	List<int> PointsValues { get; }

	List<int> PointsWeights { get; }
}
