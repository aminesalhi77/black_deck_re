using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class CardCollectionPanel : BaseElement
{
	[CompilerGenerated]
	private static Action<CardCollectionPanel> m_OnDisableUseState;

	[CompilerGenerated]
	private static Action m_OnUpdateScroll;

	private const float FadeDuration = 0.3f;

	[SerializeField]
	private CanvasGroup useState;

	[SerializeField]
	private CardUI useCard;

	[SerializeField]
	private GodCard useGodCard;

	[SerializeField]
	private TMP_Text capacityUnitsText;

	[SerializeField]
	private TMP_Text capacityHeroesText;

	[SerializeField]
	private GameObject unitsCapacityState;

	[SerializeField]
	private GameObject heroesCapacityState;

	[SerializeField]
	private GameObject capacityState;

	[SerializeField]
	private CardCollectionTitlePanel cardCollectionTitlePanel;

	[SerializeField]
	private CardsDynamicGrid cardsDynamicGrid;

	[SerializeField]
	private GodsCardsDynamicGrid godsCardsDynamicGrid;

	[SerializeField]
	private TabsPanel tabsPanel;

	[SerializeField]
	private GameObject useCardState;

	[SerializeField]
	private GameObject useGodCardState;

	[SerializeField]
	private GameObject cardsState;

	[SerializeField]
	private GameObject godsState;

	[SerializeField]
	private GameObject altarsState;

	[SerializeField]
	private Transform altarsRoot;

	private IFeatureCardCollection _featureCardCollection;

	private IFeatureDecks _featureDecks;

	private IFeatureTutorial _featureTutorial;

	private IFeatureGuildBoss _featureGuildBoss;

	private IFeatureGuildWar _featureGuildWar;

	private IFeatureGods _featureGods;

	private IFeatureGodsDecks _featureGodsDecks;

	private IFeatureTimer _featureTimer;

	private CardsDynamicGrid _currentCardsDynamicGrid;

	private Tween _useStateTween;

	private DataTypes.CardsSortType _cardsSortType;

	private DataTypes.GodsSortType _godsSortType;

	private IReadOnlyList<IDeckCard>[] _decks;

	private IDeckCard[] _leadersCards;

	private List<ICardBase> _fullCards;

	private List<ICardBase> _unitCards;

	private List<ICardBase> _heroCards;

	private List<ICardBase> _currentCards;

	private int _tabIndex;

	private IDeckCard _upgradeDeckCard;

	private IExpCard _resourceExpCard;

	private Func<IDeckCard, List<ICardBase>> _upgradeCardsFunc;

	private Func<List<ICardBase>> _convertCardsFunc;

	private Func<IEnumerable<IDeckCard>, IEnumerable<IDeckCard>> _customCardFilter;

	private FilterUpgradeCardPopUp.FilterUpgradeType _filterUpgradeType;

	private ICardBase? _firstCard;

	private readonly List<AltarPanel> _altarPanels;

	private const int MinimumSlots = 12;

	private string _deckId;

	private int _deckCount;

	private ConfigEnums.DeckType _deckType;

	private int _deckIndex;

	private bool _isGods;

	private CardFilter _cardFilter;

	private IReadOnlyList<string> _availableTags;

	public DataTypes.CardsSortType CardsSortType => DataTypes.CardsSortType.Stars;

	public CardsDynamicGrid CardsDynamicGrid => null;

	public bool IsDisabled { get; set; }

	public IReadOnlyList<ICardBase> FullCards => null;

	private bool IsUpgradedState => false;

	private bool IsConvertedState => false;

	public static event Action<CardCollectionPanel> OnDisableUseState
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

	public static event Action OnUpdateScroll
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

	public void Setup(string deckId, ConfigEnums.DeckType deckType, bool isSetCards, IReadOnlyList<string> availableTags)
	{
	}

	public override void ResetElement()
	{
	}

	public IEnumerable<ICardBase> GetCards()
	{
		return null;
	}

	public IEnumerable<ICardBase> GetResourceItems()
	{
		return null;
	}

	public bool Refresh()
	{
		return false;
	}

	public void SetUsedEquipState(bool isUseState, IDeckCard deckCard)
	{
	}

	public void SetUpgradeCards(IDeckCard upgradeDeckCard, Func<IDeckCard, List<ICardBase>> filterCardsFunc = null)
	{
	}

	public void SetConverterCards(IExpCard expCard, Func<List<ICardBase>> filterCardsFunc = null)
	{
	}

	private void UpdateCards()
	{
	}

	private void SetInUsedState(bool isInUsedState)
	{
	}

	public void SetCapacityState(bool isCapacityState)
	{
	}

	public void OnDisableUseStateTap()
	{
	}

	public void UpdateDeckLabels()
	{
	}

	public CardDynamicElement FindCard(ICardBase deckCard)
	{
		return null;
	}

	public CardDynamicElement FindResourceItem(IResourceItem resourceItem)
	{
		return null;
	}

	public CardDynamicElement FindCard(string cardName, out int index)
	{
		index = default;
		return null;
	}

	public void UpToFirst(CardDynamicElement element)
	{
	}

	public void SetSelectedDeck(int deckIndex)
	{
	}

	private void UpdateNotAllowedStates(bool isCheckNotAllowed)
	{
	}

	private void OnTabSelected(TabInfo tabInfo)
	{
	}

	private void ApplyFilters()
	{
	}

	private void UpdateFavoritesCards()
	{
	}

	private void SortForTutorialBottle()
	{
	}

	private void SortCards()
	{
	}

	private int SortComparison(DynamicElement<CardUI, ICardBase> item1, DynamicElement<CardUI, ICardBase> item2)
	{
		return 0;
	}

	private int GodsSortComparison(DynamicElement<CardUI, ICardBase> item1, DynamicElement<CardUI, ICardBase> item2)
	{
		return 0;
	}

	private int AltarsSortComparison(AltarPanel item1, AltarPanel item2)
	{
		return 0;
	}

	private void UpdateCapacityText()
	{
	}

	private void OnDeckChanged(string changedDeckId)
	{
	}

	public void OnSortChanged(int sortTypeValue)
	{
	}

	public void OnFilterChanged(CardFilter cardFilter)
	{
	}

	public void OnFilterUpgradeCardChanged(FilterUpgradeCardPopUp.FilterUpgradeType filterUpgradeType)
	{
	}

	private void StopAnimations()
	{
	}

	private void RemoveNewCardsBadge(List<ICardBase> cards)
	{
	}

	private void CheckNewGodsCardsBadge()
	{
	}
}
