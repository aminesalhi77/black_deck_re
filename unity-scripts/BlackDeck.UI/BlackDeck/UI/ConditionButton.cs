using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.UI;

public class ConditionButton : BaseElement
{
	private readonly List<IPoolElement> _dynamicElements;

	[SerializeField]
	private Transform conditionContainer;

	private IConfigShopPack? _packConfig;

	public void Setup(string packId)
	{
	}

	public override void ResetElement()
	{
	}

	public void ShowInfoPopUp()
	{
	}
}
