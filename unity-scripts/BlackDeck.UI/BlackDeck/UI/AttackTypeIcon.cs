using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.UI;

public class AttackTypeIcon : BaseElement
{
	[SerializeField]
	private RectTransform mainRect;

	[SerializeField]
	[Space]
	private DownloadImage effectIcon;

	[SerializeField]
	private DownloadImage attackTypeIcon;

	[Space]
	[SerializeField]
	private bool clickable;

	private const string Localization = "Info.CardInfo.Text.";

	private string _infoLabel;

	private string _infoText;

	public void Setup(IDeckCard deckCard)
	{
	}

	public void Setup(string effectName, string attackTypeName, IReadOnlyList<string> effects)
	{
	}

	public override void ResetElement()
	{
	}

	private void SetupInfo(string attackType, IReadOnlyList<string> elements)
	{
	}

	public void ShowInfo()
	{
	}
}
