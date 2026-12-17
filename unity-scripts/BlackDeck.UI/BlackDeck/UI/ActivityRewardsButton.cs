using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class ActivityRewardsButton : MonoBehaviour
{
	[SerializeField]
	private TextMeshProUGUI timerText;

	[SerializeField]
	private RectTransform buttonPos;

	[SerializeField]
	private GameObject alert;

	[Space]
	[SerializeField]
	private Image icon;

	[SerializeField]
	private Material grayScale;

	private IFeatureRewards _featureRewards;

	private IFeatureRank _featureRank;

	private int _lastRewardsCount;

	public void Setup()
	{
	}

	public void ResetElement()
	{
	}

	private void CheckTimerText()
	{
	}

	public void OnButtonClicked()
	{
	}
}
