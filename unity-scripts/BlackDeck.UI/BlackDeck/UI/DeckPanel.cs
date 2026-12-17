using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.UI;

public class DeckPanel : PoolElement
{
	[SerializeField]
	protected GameObject normalState;

	[SerializeField]
	protected GameObject godsState;

	[Space]
	[SerializeField]
	protected CardHeroUI heroCard;

	[SerializeField]
	protected List<CardUI> deckCards;

	[SerializeField]
	protected List<GodCard> godsCards;

	[SerializeField]
	protected List<DeckCardColor> cardColors;

	[SerializeField]
	protected Color grayColor;

	[SerializeField]
	protected RectTransform godsStateRect;

	[SerializeField]
	protected float godsGrayScale;

	private IFeatureDecks _featureDecks;

	private IFeatureCardCollection _featureCardCollection;

	private IFeatureGuildBoss _featureGuildBoss;

	private IFeatureGuildWar _featureGuildWar;

	private IFeatureGodsDecks _featureGodsDecks;

	private IFeatureGods _featureGods;

	private string _deckSId;

	private ConfigEnums.DeckType _deckType;

	private bool _isGray;

	private bool _isGods;

	private readonly List<CardUI> AllCards;

	public string DeckSId => null;

	public string LeaderId => null;

	public CardHeroUI HeroCard => null;

	public IReadOnlyList<CardUI> DeckCards => null;

	public List<string> CardIds => null;

	public override void OnCreate()
	{
	}

	public void Setup(string deckSId, ConfigEnums.DeckType deckType)
	{
	}

	public void Setup(IReadOnlyList<IDeckCard> cards, ConfigEnums.DeckType deckType, bool isGray)
	{
	}

	private IDeckCard GetCard(IReadOnlyList<IDeckCard> cards, ref int index)
	{
		return null;
	}

	public override void ResetElement()
	{
	}

	private void OnDeckChanged(string changedDeckId)
	{
	}

	public void Refresh()
	{
	}

	public void SetUsedEquipState(bool isUseState, bool isLeader = false)
	{
	}

	public void UnEquip(IDeckCard cardData)
	{
	}

	public bool CheckSwapCards(ICardBase card1, CardUI card2)
	{
		return false;
	}

	private void UpdateNotAllowedStates()
	{
	}

	private void UpdateNotAllowedState(CardUI cardUI)
	{
	}

	private void SetColorGray(bool isGray)
	{
	}

	private void CheckAltarSlot(CardUI deckCard, int index)
	{
	}
}
