using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class PVPFakeCardRarities : IPVPFakeCardRarities
{
	[SerializeField]
	private int deckPower;

	[SerializeField]
	private List<PVPFakeCardRarity> rarities;

	public int DeckPower => 0;

	public IReadOnlyList<IPVPFakeCardRarity> Rarities => null;
}
