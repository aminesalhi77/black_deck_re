using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class CheatsCardsWindow : BaseWindow
{
	[SerializeField]
	protected ScrollRect scroll;

	[SerializeField]
	protected CheatCardsDynamicGrid cheatCardsDynamicGrid;

	[SerializeField]
	private TMP_InputField inputField;

	[SerializeField]
	[Space]
	private FilterSparringPitCardPopUp filterPopUp;

	[SerializeField]
	private FilterStateButton filterStateButton;

	private IFeatureCheats _featureCheats;

	private IFeatureCardCollection _featureCardCollection;

	private List<IDeckCard> _cards;

	private string _searchName;

	private CardFilter _cardFilter;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public override void OnCreate()
	{
	}

	protected override void ResetWindow()
	{
	}

	public void Setup()
	{
	}

	public void OnApplyTap()
	{
	}

	public override void Hide(bool animated = true)
	{
	}

	public void OnFilterTap()
	{
	}

	private void ApplyFilters()
	{
	}

	private void OnCardTap(CardUI card)
	{
	}

	private void OnEndEdit(string value)
	{
	}

	private void OnFilterChanged(CardFilter cardFilter)
	{
	}

	private void OnCardTypeChanged(ConfigEnums.CardTypes cardType)
	{
	}

	private void SetupFilterButton()
	{
	}

	private void OnFilterPopUpClose()
	{
	}

	private List<IDeckCard> GetCards()
	{
		return null;
	}
}
