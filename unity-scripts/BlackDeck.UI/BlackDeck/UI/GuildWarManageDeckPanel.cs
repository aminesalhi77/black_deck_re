using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class GuildWarManageDeckPanel : BaseElement
{
	[SerializeField]
	private TMP_Text deckPowerText;

	[SerializeField]
	private TMP_Text deckNameText;

	[SerializeField]
	private AutoEquipPanel autoEquipPanel;

	[SerializeField]
	private GuildWarManageDecksCardsPanel cardsPanel;

	private string _deckId;

	private ConfigEnums.DeckType _deckType;

	private IReadOnlyList<string> _availableTags;

	private bool _isGods;

	private IFeatureDecks _featureDecks;

	private IFeatureGodsDecks _featureGodsDecks;

	private IFeatureAutoEquipDeck _featureAutoEquipDeck;

	public override void OnCreate()
	{
	}

	public void Setup(string deckId, ConfigEnums.DeckType deckType, IReadOnlyList<string> availableTags)
	{
	}

	public override void ResetElement()
	{
	}

	private void UpdateDeckPower()
	{
	}

	private void UpdateDeckName()
	{
	}

	private IReadOnlyList<IDeckCard> GetDeckCards()
	{
		return null;
	}

	private void OnDeckChanged(string changedDeckId)
	{
	}

	private void OnAutoEquipDeck(string changedDeckId)
	{
	}

	private void UpdateInfo()
	{
	}

	public void OnAutoEquipTap()
	{
	}

	public void OnEditTap()
	{
	}
}
