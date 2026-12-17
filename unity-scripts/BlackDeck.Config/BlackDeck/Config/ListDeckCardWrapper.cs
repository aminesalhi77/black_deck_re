using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class ListDeckCardWrapper : IListDeckCardWrapper
{
	[SerializeField]
	private List<IDataModelCard> _cards;

	public IReadOnlyList<IDataModelCard> Cards => null;
}
