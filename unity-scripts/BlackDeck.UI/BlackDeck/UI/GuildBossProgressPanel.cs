using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class GuildBossProgressPanel : BaseElement
{
	[SerializeField]
	private Slider slider;

	[SerializeField]
	private List<ProgressChest> lines;

	[SerializeField]
	private List<float> checkPoints;

	private IFeaturePackage _featurePackage;

	public override void OnCreate()
	{
	}

	public (int, float) CalculateSliderValue(IConfigGuildBossReward rewardConfig, long score)
	{
		return default;
	}

	public override void ResetElement()
	{
	}
}
