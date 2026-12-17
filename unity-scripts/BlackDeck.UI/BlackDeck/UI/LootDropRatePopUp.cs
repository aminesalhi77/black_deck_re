using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class LootDropRatePopUp : BaseWindowWithData<LootDropRatePopUpData>, ISubWindow
{
	private readonly List<IPoolElement> _poolElements;

	[SerializeField]
	private DownloadImage icon;

	[SerializeField]
	private ParticleSystem shineEffect;

	[Space]
	[SerializeField]
	private TMP_Text price;

	[SerializeField]
	private TMP_Text header;

	[SerializeField]
	private TMP_Text description;

	[SerializeField]
	[Space]
	private RectTransform lootContainer;

	[SerializeField]
	private Table probabilityTable;

	[Space]
	[SerializeField]
	private AdButtonView adButtonView;

	private IFeatureShopPacks _featureShopPacks;

	private IFeatureAdRewards _featureAdRewards;

	private IFeatureTimer _featureTimer;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public void OnBuyButtonClick()
	{
	}

	public void OnAdButtonClick()
	{
	}

	protected override void OnOpen()
	{
	}

	protected override void ResetWindow()
	{
	}

	private void InitWindow(string packageId)
	{
	}

	private void CreateLoot(IEnumerable<IGameItemWeight> gameItemsWeight)
	{
	}

	private void CreateProbabilityTable(IEnumerable<IGameItemWeight> gameItemsWeight)
	{
	}

	private void SetShineEffectColor(Color color)
	{
	}

	private string TableLocalize(string key)
	{
		return null;
	}

	private void OnTimerUpdatedHandler()
	{
	}
}
