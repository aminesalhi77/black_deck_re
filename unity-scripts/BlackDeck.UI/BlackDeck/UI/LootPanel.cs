using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.UI;

public class LootPanel : BaseElement
{
	[SerializeField]
	protected EffectScroll lootScrollRect;

	[SerializeField]
	protected GameObject noLootPanel;

	private readonly List<LootItem> _lootItems;

	private readonly List<AdButton> _adRewardItems;

	private bool _isScroll;

	private IFeatureRank _featureRank;

	public void Setup(IReadOnlyList<IDataModelItem> loot, bool isShowPackage = false)
	{
	}

	public override void ResetElement()
	{
	}

	public void StartAnimation(float timeScale, float startTime = 0.45f)
	{
	}

	private void OnStartAnimation(int index)
	{
	}

	public void RemoveAdReward()
	{
	}

	public void AddAdRewards(IReadOnlyList<IDataModelItem> reward, float timeScale, float startTime = 0.45f)
	{
	}

	public void ShowInstantly()
	{
	}

	public void Hide()
	{
	}

	public void SetNoReward(bool isNoReward)
	{
	}

	public void SetDisabledState(bool isDisabledState)
	{
	}

	private void UpdateScroll()
	{
	}
}
