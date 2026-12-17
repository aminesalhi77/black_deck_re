using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.UI;

public class FragmentSummonPanel : BaseElement
{
	[SerializeField]
	private RectTransform contentTransform;

	[SerializeField]
	private FragmentSummonDynamicGrid fragmentSummonGrid;

	[SerializeField]
	private FilterStateButton filterStateButton;

	[SerializeField]
	private FragmentSummonFilterCardPopUp filterCardPopUp;

	[SerializeField]
	private GameObject noItemsPanel;

	private IFragmentSummonConfig _fragmentSummonConfig;

	private IFeatureFragmentSummon _featureFragmentSummon;

	private Dictionary<int, IEnumerable<IFragmentSummonCardConfig>> _cardsGroup;

	private List<FragmentSummonDynamicGridController> _dynamicGridControllers;

	private IReadOnlyList<IFragmentSummonCardConfig> _cards;

	private List<IFragmentSummonCardConfig> _filtered;

	private List<IFragmentSummonCardConfig> _unlockedCards;

	private List<IFragmentSummonCardConfig> _completedCards;

	private List<IFragmentSummonCardConfig> _lockedCards;

	private readonly float _gridHeaderHeight;

	private readonly float _gridBaseHeight;

	private readonly int _gridConstraintCount;

	public override void OnCreate()
	{
	}

	public override void ResetElement()
	{
	}

	public void Setup()
	{
	}

	public void Refresh(string cardId)
	{
	}

	public void OnFilterTap()
	{
	}

	private void Refresh(FragmentSummonFilterCardPopUp.FilterChanges changes)
	{
	}

	private void FilterChanged(FragmentSummonFilterCardPopUp.FilterChanges changes)
	{
	}

	private List<IConfigCard> GetCardsConfigs(IEnumerable<IFragmentSummonCardConfig> cardsConfigsByRank)
	{
		return null;
	}

	private float CalculateGridElementHeight(int totalCardsCount)
	{
		return 0f;
	}

	private void GetCardsGroupsByRank(IReadOnlyList<IFragmentSummonCardConfig> cards)
	{
	}

	private void PrepareGridControllers()
	{
	}

	private void OnFilterPopUpClose()
	{
	}

	private void SetupFilterButton()
	{
	}
}
