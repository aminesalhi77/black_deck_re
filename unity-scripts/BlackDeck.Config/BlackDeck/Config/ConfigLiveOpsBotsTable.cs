using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

internal class ConfigLiveOpsBotsTable : BaseConfig, IConfigLiveOpsBotsTable
{
	[SerializeField]
	private int startBotsPointsValue;

	[SerializeField]
	private Vector2 startValueCorrection;

	[SerializeField]
	private Vector2 screenOpenCorrection;

	[SerializeField]
	private float groupFillingStartPercent;

	[SerializeField]
	private int groupFillingTime;

	[SerializeField]
	private int leaderboardRefreshTime;

	[SerializeField]
	private List<int> pointsValues;

	[SerializeField]
	private List<int> pointsWeights;

	public int StartBotsPointsValue => 0;

	public Vector2 StartValueCorrection => default;

	public Vector2 ScreenOpenCorrection => default;

	public float GroupFillingStartPercent => 0f;

	public int GroupFillingTime => 0;

	public int LeaderBoardRefreshTime => 0;

	public List<int> PointsValues => null;

	public List<int> PointsWeights => null;

	public void UpdateData(LiveOpsBotsTableCommonData commonData)
	{
	}
}
