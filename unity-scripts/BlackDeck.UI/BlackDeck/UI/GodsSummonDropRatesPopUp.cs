using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.UI;

public class GodsSummonDropRatesPopUp : BaseWindow
{
	[SerializeField]
	private List<GodsSummonDropRateItem> dropRateItems;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	protected override void OnOpen()
	{
	}

	protected override void ResetWindow()
	{
	}
}
