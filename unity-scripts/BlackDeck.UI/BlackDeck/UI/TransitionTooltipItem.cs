using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class TransitionTooltipItem : PoolElement
{
	[SerializeField]
	[Space]
	private TMP_Text label;

	[SerializeField]
	private DownloadImage icon;

	[Space]
	[SerializeField]
	private Shadow iconShadow;

	private Action<RectTransform> _action;

	public ConfigEnums.TransitionTooltipItemType ItemType { get; private set; }

	public void OnButtonClick()
	{
	}

	public void Setup(string spriteName, string text, Action<RectTransform> action, ConfigEnums.TransitionTooltipItemType type = ConfigEnums.TransitionTooltipItemType.None)
	{
	}

	public void SetStateShadow(bool state)
	{
	}

	public override void ResetElement()
	{
	}
}
