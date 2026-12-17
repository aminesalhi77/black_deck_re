using System.Collections.Generic;
using BlackDeck.Analytics;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class FastSacrificeSettingsPopUp : BaseWindow, IAnalyticsWindow
{
	[SerializeField]
	private Toggle button1Status;

	[SerializeField]
	private Toggle button2Status;

	[SerializeField]
	private Toggle button3Status;

	private IFeatureSettings _featureSettings;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public IReadOnlyDictionary<string, object> ScreenShowAnalytics => null;

	public void OnUseRareTap()
	{
	}

	public void OnUseEpicTap()
	{
	}

	public void OnUseBrewTap()
	{
	}

	protected override void OnOpen()
	{
	}
}
