using System;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public abstract class BaseCardUpgradeWindow : BaseWindowWithData<CardUpgradeWindowData>, ITopPanelWindow
{
	[SerializeField]
	protected TopPanel topPanel;

	[SerializeField]
	protected ScrollRect scrollRect;

	[SerializeField]
	protected SelectedPanel selectedPanel;

	[SerializeField]
	protected CardCollectionPanel cardCollectionPanel;

	[SerializeField]
	protected CardCollectionTitlePanel cardCollectionTitlePanel;

	[SerializeField]
	protected FilterUpgradeCardPopUp filterUpgradeCardPopUp;

	protected IFeatureCardSkins FeatureCardSkins;

	protected IFeatureDecks FeatureDecks;

	protected IFeatureCardCollection FeatureCardCollection;

	protected IFeatureEquipmentCollection FeatureEquipmentCollection;

	protected IFeatureFoil FeatureFoil;

	protected IFeatureFuse FeatureFuse;

	protected IDeckCard? DeckCard;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public ITopPanel TopPanel => null;

	protected override void OnOpen()
	{
	}

	protected override void ResetWindow()
	{
	}

	public override void OnVisible()
	{
	}

	protected virtual void SelectCard(CardDynamicElement card)
	{
	}

	private void CheckCard(IDeckCard card, CardDynamicElement cardElement, Action<CardDynamicElement> onComplete)
	{
	}

	private void CheckEquipments(IDeckCard card, Action onComplete)
	{
	}

	private void CheckFoil(IDeckCard card, CardDynamicElement cardElement, Action<CardDynamicElement> onComplete)
	{
	}

	private void ResetCardFoil(IDeckCard card, CardDynamicElement cardElement, Action<CardDynamicElement> onComplete)
	{
	}

	private void CheckCardSkins(IDeckCard card, CardDynamicElement cardElement, Action<CardDynamicElement> onComplete)
	{
	}

	private void UnEquipAllEquipment(IDeckCard card, Action onComplete)
	{
	}

	private void SelectCardNext(CardDynamicElement card)
	{
	}

	protected virtual void SetSelectedCard(CardDynamicElement card, bool isSelected, CardUI tappedCard = null)
	{
	}

	protected virtual void SetSelectedCard(ICardBase card, bool isSelected, CardUI tappedCard = null)
	{
	}

	private void OnDeckChanged(string changedDeckId)
	{
	}

	private void OnCardsChanged()
	{
	}

	private void OnCardDestroyed(string id)
	{
	}

	private void OnUpdateScroll()
	{
	}

	private void OnCardTap(CardUI cardUi)
	{
	}

	private void OnCardUnselectTap(CardUI cardUi)
	{
	}

	private void SelectUnselectCard(ICardBase cardBase, bool isCollection, CardUI tappedCard)
	{
	}

	private void OnFilterChanged(CardFilter cardFilter)
	{
	}

	private void OnFilterUpgradeCardChanged(FilterUpgradeCardPopUp.FilterUpgradeType filterUpgradeType)
	{
	}

	private void SelectCards()
	{
	}

	private void RestoreMergeResources()
	{
	}
}
