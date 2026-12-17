using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class CodexCardsWindow : BaseWindow
{
	[SerializeField]
	private CodexFilterPopUp codexFilterPopUp;

	[SerializeField]
	private FilterStateButton filterStateButton;

	[SerializeField]
	private TMP_Text titleText;

	[SerializeField]
	private FractionIcon fractionIcon;

	[SerializeField]
	private TMP_Text cardCounterText;

	[SerializeField]
	private ScrollRect scrollRect;

	[SerializeField]
	private RectTransform container;

	[SerializeField]
	private GameObject emptyState;

	private IFeatureCodex _featureCodex;

	private IFeatureCardCollection _featureCardCollection;

	private bool _isDirty;

	private ConfigEnums.FractionType _fraction;

	private ConfigEnums.RarityType _selectedRarity;

	private ConfigEnums.AttackTypes _selectedAttackType;

	private ConfigEnums.CardTypes _selectedCardType;

	private int _tribe;

	private readonly List<CodexCardCategoryHeader> _categoryHeaders;

	private readonly List<CodexCardsGrid> _categoryCards;

	private readonly string _cardsCountFormat;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public void Setup(ConfigEnums.FractionType fraction)
	{
	}

	protected override void ResetWindow()
	{
	}

	public void OnFilterButtonTap()
	{
	}

	private void Update()
	{
	}

	private void RefreshCardList()
	{
	}

	private void RefreshCardCounters()
	{
	}

	private void SetDirty()
	{
	}

	private void OnRarityChanged(ConfigEnums.RarityType rarity)
	{
	}

	private void OnAttackTypeChanged(ConfigEnums.AttackTypes attackType)
	{
	}

	private void OnCardTypeChanged(ConfigEnums.CardTypes cardType)
	{
	}

	private void OnFilterPopUpClose()
	{
	}

	private void SetupFilterButton()
	{
	}

	private void OnCardTribeChanged(int tribeId)
	{
	}

	private void OnResetFiltersClicked()
	{
	}
}
