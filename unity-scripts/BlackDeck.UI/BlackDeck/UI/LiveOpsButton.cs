using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class LiveOpsButton : BaseElement
{
	[Header("Components")]
	[SerializeField]
	private TMP_Text eventsLabel;

	[SerializeField]
	private GameObject eventsStarsParticle;

	[SerializeField]
	private GameObject eventsLightParticle;

	[SerializeField]
	private GameObject activeEventBack;

	[SerializeField]
	private DownloadImage eventIconImage;

	[SerializeField]
	private Image lineImage;

	[SerializeField]
	private RectTransform lineRect;

	[SerializeField]
	private RectTransform lineMaskRect;

	[SerializeField]
	private TimerBarUI eventTimerBar;

	private IFeatureLiveOps _featureLiveOps;

	private bool _isActive;

	private bool _isLocked;

	private Sequence _shineSequence;

	private readonly float _shineRepeatTime;

	private readonly float _shineSpeed;

	private readonly float _shinePosDelta;

	private readonly List<string> _activeLiveOpsIds;

	private string _tournamentKey;

	private readonly string _posTextFormat;

	private const string ButtonLocalizeKey = "Windows.Event.MainMenuBTN";

	public void Setup(IFeatureLiveOps featureLiveOps)
	{
	}

	public override void ResetElement()
	{
	}

	public void UpdateEventsButton()
	{
	}

	private void EnableEventsButtonsAnimations(bool isEnable)
	{
	}

	private void StartShineAnimation()
	{
	}
}
