using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class FuseTabContent : BaseElement
{
	[SerializeField]
	private SummonSnapScroll summonSnapScroll;

	[SerializeField]
	[Space]
	private List<FuseSubCard> fuseSubCards;

	[Space]
	[SerializeField]
	private SwapStateButton fuseButton;

	[SerializeField]
	private GameObject limitedTimeState;

	[Space]
	[SerializeField]
	private List<FuseSubCard> fuseSubSlots;

	[SerializeField]
	private GameObject fuseSubSlotsRoot;

	[SerializeField]
	[Space]
	private SwapStateButton subFuseButton;

	[SerializeField]
	private RectTransform triangle;

	[Space]
	[SerializeField]
	private CanvasGroup limitedCanvasGroup;

	[SerializeField]
	private GameObject limitPanelRoot;

	[SerializeField]
	private TextMeshProUGUI limitText;

	private IFeatureAlerts _featureAlerts;

	private IFeatureFuse _featureFuse;

	private IFeatureCardCollection _featureCardCollection;

	private List<IConfigCard> _configsFuseCards;

	private IReadOnlyList<IConfigFuseCard> _fuseCards;

	private IConfigFuseCard _mainFuseSelect;

	private FuseSubCard _selected;

	private int _id;

	private UniTask _fuse;

	private Tween _fadetweenTween;

	public override void OnCreate()
	{
	}

	public void Setup()
	{
	}

	public override void ResetElement()
	{
	}

	private void RefreshElement()
	{
	}

	private void OnCurrentCardChanged(int id)
	{
	}

	private void UpdateSubFuseCardSlots()
	{
	}

	private void UpdateCardsHandler()
	{
	}

	public void MainFuseButtonClick()
	{
	}

	public void SubFuseButtonCLick()
	{
	}

	private void OnSelectedCardChanged(string mainFuseId, int slotIndex, string cardFullId)
	{
	}

	private void OnSelectSubFuse(FuseSubCard selected)
	{
	}

	private void OnFuseRefreshed()
	{
	}

	private void UpdateTrianglePosition()
	{
	}
}
