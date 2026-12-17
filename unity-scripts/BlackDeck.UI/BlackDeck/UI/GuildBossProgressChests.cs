using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class GuildBossProgressChests : BaseElement
{
	[SerializeField]
	private Slider slider;

	[SerializeField]
	private RectTransform sliderRectTransform;

	[SerializeField]
	private TMP_Text scoreText;

	[SerializeField]
	private Transform leftChestPosition;

	[SerializeField]
	private Transform rightChestPosition;

	[SerializeField]
	private float sliderLeft;

	private ProgressChest _leftChest;

	private ProgressChest _rightChest;

	public void Setup(IConfigGuildBossReward rewardConfig, long score)
	{
	}

	private ProgressChest AddChest(string chestName, Transform position)
	{
		return null;
	}

	public override void ResetElement()
	{
	}
}
