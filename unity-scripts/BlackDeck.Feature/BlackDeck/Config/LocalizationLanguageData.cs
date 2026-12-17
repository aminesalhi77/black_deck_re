using System;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class LocalizationLanguageData : ILocalizationLanguageData
{
	[SerializeField]
	private string language;

	[TextArea(1, 1000)]
	[SerializeField]
	private string translation;

	[SerializeField]
	private bool isRichText;

	public string Language => null;

	public string Translation => null;
}
