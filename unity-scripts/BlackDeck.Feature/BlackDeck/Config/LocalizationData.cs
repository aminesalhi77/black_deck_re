using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class LocalizationData : ILocalizationData
{
	[SerializeField]
	private string id;

	[SerializeField]
	[Space]
	private List<LocalizationLanguageData> languagesData;

	public string ID => null;

	public IReadOnlyList<ILocalizationLanguageData> LanguagesData => null;
}
