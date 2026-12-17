using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.UI;

public class SummonGuaranteedCounterPanel : BaseElement
{
	[SerializeField]
	private RectTransform panelRect;

	[Space]
	[SerializeField]
	private GameObject unitSeparator;

	[SerializeField]
	private GameObject heroSeparator;

	private readonly List<SummonGuaranteedCounterItem> _items;

	private IFeatureLiveOps _featureLiveOps;

	private IFeatureSummon _featureSummon;

	public override void ResetElement()
	{
	}

	public void Setup(string summonType)
	{
	}

	private void DisableSeparators()
	{
	}
}
