using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.UI;

public class ConverterParamPanel : BaseElement
{
	[SerializeField]
	private List<LootItem> lootItems;

	public void Setup(IReadOnlyList<IConfigConverterItem> items)
	{
	}

	public override void ResetElement()
	{
	}
}
