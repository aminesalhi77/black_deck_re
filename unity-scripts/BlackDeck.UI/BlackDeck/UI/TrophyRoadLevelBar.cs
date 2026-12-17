using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class TrophyRoadLevelBar : BaseElement
{
	[SerializeField]
	private TrophyRoadLevelItem nextLevelItem;

	[SerializeField]
	private DownloadImage progressCurrencyImage;

	[SerializeField]
	private TMP_Text levelProgressText;

	[SerializeField]
	private Slider defaultProgressSlider;

	[SerializeField]
	private Slider bonusProgressSlider;

	[SerializeField]
	private TrophyRoadColorElement[] trophyRoadColorElements;

	public void Setup(IConfigTrophyRoad config, IDataModelMission nextRewardMission, int nextLevel, bool isCompleted)
	{
	}

	public override void ResetElement()
	{
	}
}
