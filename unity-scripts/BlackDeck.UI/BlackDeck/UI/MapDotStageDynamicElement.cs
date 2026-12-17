using System;
using System.Collections.Generic;

namespace BlackDeck.UI;

public class MapDotStageDynamicElement : DynamicElement<MapDotStageUI, MapDotStage>
{
	private IFeaturePreBattleWindows _featurePreBattleWindows;

	private IFeaturePossibleLoot _featurePossibleLoot;

	private IFeatureCampaign _featureCampaign;

	public int Index { get; private set; }

	protected override void OnSetupView(MapDotStageUI view)
	{
	}

	public void UpdateView()
	{
	}

	protected override void OnResetView(MapDotStageUI view)
	{
	}

	private bool SetCampaignImage(MapDotStageUI stageUI, List<IReadOnlyList<IDataModelItem>> loots)
	{
		return false;
	}

	private void OnCampaignTap()
	{
	}

	private void OnCampaignLockedTap()
	{
	}

	private void OnDungeonTap()
	{
	}

	private void OnDungeonLockedTap()
	{
	}

	public void PlayOpenFX(Action onComplete)
	{
	}
}
