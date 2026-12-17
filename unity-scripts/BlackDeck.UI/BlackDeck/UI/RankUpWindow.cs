using System;
using System.Collections.Generic;
using BlackDeck.Data;
using Coffee.UIEffects;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class RankUpWindow : BaseWindow
{
	[Header("Unique")]
	[SerializeField]
	private TextMeshProUGUI rankText;

	[Space]
	[SerializeField]
	private TextMeshProUGUI staminaText;

	[SerializeField]
	private TextMeshProUGUI[] upgradesTextsOld;

	[SerializeField]
	private TextMeshProUGUI[] upgradesTextsNew;

	[SerializeField]
	private GameObject unlockState;

	[SerializeField]
	private TextMeshProUGUI unlockText;

	[SerializeField]
	private LootPanel lootPanel;

	[SerializeField]
	[Space]
	private RectTransform effectRoot;

	[SerializeField]
	private RectTransform leftWingTr;

	[SerializeField]
	private RectTransform rightWingTr;

	[SerializeField]
	private RectTransform wingsRoot;

	[SerializeField]
	private RectTransform circleRoot;

	[SerializeField]
	private RectTransform titleRoot;

	[SerializeField]
	private CanvasGroup infoRoot;

	[SerializeField]
	private CanvasGroup effectCanvas;

	[SerializeField]
	private CanvasGroup fxCanvas;

	[SerializeField]
	private CanvasGroup titleCanvas;

	[Space]
	[SerializeField]
	private UIShiny titleShiny;

	[Space]
	[SerializeField]
	private CanvasGroup bg;

	private const string VALUE_NEW_FORMAT = "<sprite name=Arrow> {0}";

	private Action _buttonAction;

	private bool _animated;

	private int _rank;

	private int _lastStage;

	private int _lastRank;

	private IFeatureResources _featureResources;

	private IFeatureRewards _featureRewards;

	private IFeaturePlayer _featurePlayer;

	private IFeatureTutorial _featureTutorial;

	private DataFeatureResources _dataFeatureResources;

	private IFeatureRank _featureRank;

	private List<IDataModelItem> _items;

	private Sequence _startAnimation;

	private Quaternion _leftWingTrRotation;

	private Quaternion _rightWingTrRotation;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	public override void OnBack()
	{
	}

	protected override void ResetWindow()
	{
	}

	protected override void OnClose()
	{
	}

	protected override void AfterClose()
	{
	}

	protected override void AfterOpen()
	{
	}

	private void SetRank()
	{
	}

	private void Cache()
	{
	}

	private void PlayAppearAnimation()
	{
	}

	public void SetupAction(Action buttonAction = null)
	{
	}

	public void OnNextClicked()
	{
	}
}
