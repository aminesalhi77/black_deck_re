using System;
using UnityEngine;

namespace BlackDeck.UI;

public class SelectCard : PoolElement
{
	public static Action<SelectCard> OnSelected;

	[SerializeField]
	private CardUI card;

	[SerializeField]
	private ExpProgressPanel cardProgressSlider;

	private IFeatureSparringPit _featureSparringPit;

	private IFeatureCardCollection _featureCardCollection;

	private IDeckCard _deckCard;

	private bool _isMaxLevelState;

	public bool IsUseMaxState { get; private set; }

	public IDeckCard DeckCard => null;

	public bool IsSelectedState => false;

	public CardDisabledState DisabledState => CardDisabledState.None;

	public override void OnCreate()
	{
	}

	public void Setup(IDeckCard deckCard, bool isCollection = true, bool isUseMaxState = true, bool isUseSlider = true)
	{
	}

	public override void ResetElement()
	{
	}

	public void SetSelectedState(bool isSelectedState)
	{
	}

	public void SetDisabledState(CardDisabledState state)
	{
	}

	public void DisableSelectedState()
	{
	}

	public void OnSelectTap()
	{
	}

	public void ChangeSelectState()
	{
	}

	private void SetMaxLevelState(bool isMaxLevelState)
	{
	}

	public void ShowCardInfo()
	{
	}
}
