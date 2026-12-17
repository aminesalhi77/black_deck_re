using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class CardLevelUpWindow : BaseCardUpgradeWindow
{
	[Space]
	[SerializeField]
	private RectTransform maxLevelPanel;

	[SerializeField]
	private TMP_Text maxLevelText;

	[SerializeField]
	private RectTransform autoSacrificeRect;

	[SerializeField]
	private GameObject autoSacrificeAlert;

	[SerializeField]
	private GameObject autoSacrificeState;

	[SerializeField]
	private GameObject autoSacrificeUndoState;

	private IFeatureCardLevelUp _featureCardLevelUp;

	private IFeatureFastSacrifice _featureFastSacrifice;

	private IFeatureCardLevelCap _featureCardLevelCap;

	private IFeatureCardCollection _featureCardCollection;

	private IFeatureSettings _featureSettings;

	private List<ICardBase> _cards;

	private List<ICardBase> _resources;

	private List<ICardBase> _selected;

	private IReadOnlyList<ICardBase> _possibleSacrifices;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	protected override void ResetWindow()
	{
	}

	public override void OnVisible()
	{
	}

	protected override void AfterOpen()
	{
	}

	protected override void AfterClose()
	{
	}

	public void OnFastSacrificeSettingsTap()
	{
	}

	public void OnFastSacrificeTap()
	{
	}

	public void OnFastSacrificeUndoTap()
	{
	}

	public void OnMaxLevelPanelTap()
	{
	}

	private void FastSacrificeTap(IReadOnlyList<ICardBase> sacrifice, bool isCheckWarningPopUps = true)
	{
	}

	protected override void SelectCard(CardDynamicElement card)
	{
	}

	protected override void SetSelectedCard(CardDynamicElement card, bool isSelected, CardUI tappedCard = null)
	{
	}

	protected override void SetSelectedCard(ICardBase card, bool isSelected, CardUI tappedCard = null)
	{
	}

	private void UpdateSelectedCard(ICardBase card, bool isSelected)
	{
	}

	private void OnResourceChanged(IEventBase eventBase)
	{
	}

	private void UpdatePossibleSacrifices()
	{
	}

	private void OnCardLevelUp(IDataEventCardLevelUp dataEventCardLevelUp)
	{
	}

	private int GetSacrificeCount(IEnumerable<ICardBase> cards)
	{
		return 0;
	}
}
