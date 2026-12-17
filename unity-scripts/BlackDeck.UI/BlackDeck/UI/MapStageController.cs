using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class MapStageController : BaseElement
{
	private const string Localization = "Windows.Map.";

	[SerializeField]
	private DownloadImage backgroundDungeonsImage;

	[SerializeField]
	private MapDotDynamicGrid mapDotDynamicGrid;

	[SerializeField]
	private MapDotStageDynamicGrid mapDotStageDynamicGrid;

	[SerializeField]
	private MapPartDynamicGrid mapPartDynamicGrid;

	[Space]
	[SerializeField]
	private Transform levelsRoot;

	[SerializeField]
	[Space]
	private ScrollRect scrollMap;

	[SerializeField]
	private ScrollArrows scrollArrows;

	[Space]
	[SerializeField]
	private TowerMenuButton towerButton;

	[SerializeField]
	[Space]
	private SpriteAnimation towerPossibleLoot;

	[Space]
	[SerializeField]
	private DungeonFactionsButton dungeonFactionsButton;

	private readonly List<MapDotStageUI> _stages;

	private IFeatureDungeons _featureDungeons;

	private IFeaturePreBattleWindows _featurePreBattleWindows;

	private IFeatureCampaign _featureCampaign;

	public Vector2 MapPosition => default;

	public override void OnCreate()
	{
	}

	public void SetupCampaign(Vector2? mapPosition)
	{
	}

	public void UpdateCampaign()
	{
	}

	public void SetupDungeons(Vector2? mapPosition)
	{
	}

	public void UpdateDungeons()
	{
	}

	public void ScrollCampaingMap(Vector2 position)
	{
	}

	public void ScrollDungeonMapToCenter(Vector2 position)
	{
	}

	public void ScrollToCenterAnimation(Vector2 position, float time, Action onComplete = null)
	{
	}

	public void PlayOpenFX(int index, Action onComplete)
	{
	}

	private void ClearStage()
	{
	}

	public override void ResetElement()
	{
	}
}
