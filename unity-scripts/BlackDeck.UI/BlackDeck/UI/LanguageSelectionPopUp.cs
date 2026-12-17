using System;
using UnityEngine;

namespace BlackDeck.UI;

public class LanguageSelectionPopUp : BaseWindow
{
	[SerializeField]
	private EffectScroll scroll;

	[SerializeField]
	private string[] availableLanguages;

	[SerializeField]
	private DefaultButton currentLanguageButtonPrefab;

	[SerializeField]
	private DefaultButton otherLanguageButtonPrefab;

	private bool _isAllLangugesButton;

	private string _currentLanguage;

	private Action<string> _onSelectLanguage;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public override void AddData(WindowData data)
	{
	}

	protected override void OnOpen()
	{
	}

	private void SetupButtons()
	{
	}

	private void SetupButton(string lang, bool isCurrent, string localizeKey)
	{
	}
}
