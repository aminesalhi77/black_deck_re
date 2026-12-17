using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.UI;

public class AutoEquipPanel : BaseElement
{
	[SerializeField]
	private GameObject alert;

	[SerializeField]
	private GameObject activeState;

	[SerializeField]
	private GameObject undoState;

	private IFeatureAutoEquipDeck _featureAutoEquipDeck;

	private IFeatureGodsDecks _featureGodsDecks;

	private bool Visibility
	{
		set
		{
		}
	}

	public override void OnCreate()
	{
	}

	public void UpdateAutoEquipState(bool isActive, string deckId, IReadOnlyList<string> availableTags)
	{
	}

	public void OnAutoEquipTapHandler(string deckId, ConfigEnums.DeckType deckType, IReadOnlyList<string> availableTags)
	{
	}
}
