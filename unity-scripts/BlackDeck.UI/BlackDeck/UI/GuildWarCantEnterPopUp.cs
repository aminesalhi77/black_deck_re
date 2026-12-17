using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class GuildWarCantEnterPopUp : BaseWindowWithData<GuildWarCantEnterPopUpData>, IGuildWindow
{
	[Header("Controller")]
	[SerializeField]
	private DownloadImage icon;

	[SerializeField]
	private TMP_Text titleText;

	[SerializeField]
	private TMP_Text descriptionText;

	[SerializeField]
	private GameObject outOfAttemptsState;

	[SerializeField]
	private GameObject pickAnotherCardsState;

	[SerializeField]
	[Space]
	private TopPanel topPanel;

	[SerializeField]
	private TimerBarUI timerBar;

	private IFeatureTimer _featureTimer;

	private IFeatureGuildWar _featureGuildWar;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	public override void ResetElement()
	{
	}

	public override void OnBack()
	{
	}

	private void OnTimerUpdated()
	{
	}
}
