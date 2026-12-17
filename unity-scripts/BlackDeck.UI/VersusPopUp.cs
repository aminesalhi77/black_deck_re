using System.Collections.Generic;
using BlackDeck;
using BlackDeck.UI;
using TMPro;
using UnityEngine;

public class VersusPopUp : AnimationBaseWindow<VersusPopUpControllerWindowData>
{
	[Header("Rect")]
	[SerializeField]
	private RectTransform VSRect;

	[Space]
	[SerializeField]
	private RectTransform cardPosUp;

	[SerializeField]
	private RectTransform cardPosDown;

	[SerializeField]
	[Header("Canvas")]
	private CanvasGroup lineCanvas;

	[SerializeField]
	private CanvasGroup VSCanvas;

	[SerializeField]
	private CanvasGroup VSLightCanvas;

	[SerializeField]
	private CanvasGroup LineLightCanvas;

	[Space]
	[SerializeField]
	private CanvasGroup ui;

	[SerializeField]
	private CanvasGroup main;

	[SerializeField]
	[Header("FX")]
	private ParticlePlay VSLight;

	[SerializeField]
	private ParticlePlay LineLight;

	[SerializeField]
	[Header("Text")]
	private TextMeshProUGUI deckPowerUpText;

	[SerializeField]
	private TextMeshProUGUI deckPowerDownText;

	[Space]
	[SerializeField]
	private TextMeshProUGUI deckPowerUpCountText;

	[SerializeField]
	private TextMeshProUGUI deckPowerDownCountText;

	[Space]
	[SerializeField]
	private LeaderboardRankPanel panelEnemy;

	[SerializeField]
	private LeaderboardRankPanel panelPlayer;

	private IFeatureBattle _featureBattle;

	private IFeatureArena _featureArena;

	private IFeatureGuildWar _featureGuildWar;

	private IFeatureApplication _featureApplication;

	private bool _isFightWithoutPlayer;

	public static bool IsComplete;

	private IBattleCard _cardEnemy;

	private IBattleCard _cardAlly;

	private BattleCardUI _cardEnemyCardUI;

	private BattleCardUI _cardAllyCardUI;

	private IDataModelArenaPlayer _enemySelected;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	protected override void ResetWindow()
	{
	}

	public override void OnBack()
	{
	}

	private void Setup()
	{
	}

	private (BattleCardUI, IBattleCard) SetupAltar(IReadOnlyList<IBattleCard> cards, RectTransform cardPos)
	{
		return default;
	}

	private (BattleCardUI, IBattleCard) Setup(IReadOnlyList<IBattleCard> cards, RectTransform cardPos)
	{
		return default;
	}

	protected override void PlayAnimation()
	{
	}

	private void AddAltarCardAnimation(BattleCardUI cardUI, Vector3 position)
	{
	}

	private void AnimationVS()
	{
	}

	private void FullReset()
	{
	}
}
