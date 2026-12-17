using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class GemMinePopUp : BaseWindow
{
	[SerializeField]
	private GameObject collectState;

	[SerializeField]
	private GameObject timerState;

	[SerializeField]
	private GameObject buttonState;

	[SerializeField]
	private GameObject maxState;

	[SerializeField]
	private TMP_Text titleText;

	[SerializeField]
	private TMP_Text levelText;

	[SerializeField]
	private TMP_Text speedText;

	[SerializeField]
	private TMP_Text capacityText;

	[SerializeField]
	private TMP_Text buttonText;

	[SerializeField]
	private TimerBarUI timerBar;

	private IFeatureGemMine _featureGemMine;

	private int _level;

	private int _capacity;

	private const ConfigEnums.ResourceType ResType = ConfigEnums.ResourceType.Gem;

	private IFeatureTimer _featureTimer;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	protected override void OnOpen()
	{
	}

	protected override void ResetWindow()
	{
	}

	public override void OnVisible()
	{
	}

	public void OnUpgradeTap()
	{
	}

	public void OnCollectTap()
	{
	}

	private void UpdateInfo()
	{
	}

	private void TimerUpdated()
	{
	}
}
