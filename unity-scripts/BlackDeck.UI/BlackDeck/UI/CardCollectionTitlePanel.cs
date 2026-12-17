using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class CardCollectionTitlePanel : BaseElement
{
	[CompilerGenerated]
	private Action<int> m_OnSortChanged;

	[CompilerGenerated]
	private Action<CardFilter> m_OnFilterChanged;

	[SerializeField]
	private RectTransform filterButtonTransform;

	[SerializeField]
	private SwapStateButton cardSortButton;

	[SerializeField]
	private CardsSortSwitcherPopUp cardsSortSwitcherPopUp;

	[SerializeField]
	private GodsSortSwitcherPopUp godsSortSwitcherPopUp;

	[SerializeField]
	private FilterStateButton filterStateButton;

	[SerializeField]
	private FilterCardPopUp filterCardPopUp;

	[SerializeField]
	private TMP_Text unitsTitleText;

	[SerializeField]
	private TMP_Text heroesTitleText;

	[SerializeField]
	private TMP_Text infoText;

	[Space]
	[SerializeField]
	private GameObject unitsAlert;

	[SerializeField]
	private GameObject heroesAlert;

	[Space]
	[SerializeField]
	private GameObject godsAlert;

	[SerializeField]
	private GameObject altarsAlert;

	private bool _isGods;

	private bool _isCardsCollection;

	private DataTypes.CardsSortType _cardsSortType;

	private DataTypes.GodsSortType _godsSortType;

	private IFeatureGods _featureGods;

	public bool IsFilter => false;

	public DataTypes.CardsSortType CardsSortType => DataTypes.CardsSortType.Stars;

	public event Action<int> OnSortChanged
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public event Action<CardFilter> OnFilterChanged
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public override void OnCreate()
	{
	}

	public void Setup(DataTypes.CardsSortType cardsSortType = DataTypes.CardsSortType.Stars, bool isCardsCollection = false, bool isGods = false)
	{
	}

	public override void ResetElement()
	{
	}

	public void OnFilterTap()
	{
	}

	public void OnSortTap()
	{
	}

	public void ResetFilters()
	{
	}

	public void UpdateFilterSelectState()
	{
	}

	public void SetInfoText(string info)
	{
	}

	private void SortChanged(int sortTypeValue)
	{
	}

	private void GodsSortChanged(int sortTypeValue)
	{
	}

	private void FilterChanged(CardFilter cardFilter)
	{
	}

	private void OnFilterPopUpClose()
	{
	}

	private void OnSortSwitcherPopUpClose()
	{
	}

	private void SetupCardSortButton()
	{
	}

	private void SetupFilterButton()
	{
	}

	private void OnGodsCardsChanged()
	{
	}

	private void SetupAlerts()
	{
	}

	public void TabSelected(int tabIndex)
	{
	}
}
