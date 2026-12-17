using System;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class LiveOpsPanelButton : PoolElement
{
	[SerializeField]
	private SwapStateButton swapStateButton;

	[SerializeField]
	private TMP_Text tabText;

	[SerializeField]
	private DownloadImage tabImageLeft;

	[SerializeField]
	private DownloadImage tabImageRight;

	[Space]
	[SerializeField]
	private Alert alert;

	private Action _onClickCallback;

	private ILocalization _localization;

	private const string textLocalizationKey = "Windows.Event.{0}.Tab";

	public SwapStateButton Button => null;

	public override void OnCreate()
	{
	}

	public void Setup(IConfigLiveOpsGroup config, Action onClickCallback)
	{
	}

	public void SetupAlert(int alertCount)
	{
	}

	public void OnClick()
	{
	}

	public override void ResetElement()
	{
	}

	public void SetClickability(bool isClickable)
	{
	}

	private void SetupBackground(string? imageKey)
	{
	}
}
