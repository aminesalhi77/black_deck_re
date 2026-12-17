using System;
using UnityEngine;

namespace BlackDeck.UI;

public class UnitTypeIcon : MonoBehaviour
{
	[Serializable]
	public class UnitTypeState
	{
		public ConfigEnums.CardTypes type;

		public GameObject state;
	}

	[SerializeField]
	private UnitTypeState[] unitTypeStates;

	public void Setup(IDeckCard deckCard)
	{
	}

	public void Setup(ConfigEnums.CardTypes type)
	{
	}
}
