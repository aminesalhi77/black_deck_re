using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
internal struct DataDeckDefault : IDataDeckDefault
{
	[SerializeField]
	internal string deckId;

	[SerializeField]
	internal List<string> startCards;

	[SerializeField]
	internal string leaderId;

	string IDataDeckDefault.DeckId => null;

	IReadOnlyList<string> IDataDeckDefault.StartCards => null;

	string IDataDeckDefault.LeaderId => null;
}
