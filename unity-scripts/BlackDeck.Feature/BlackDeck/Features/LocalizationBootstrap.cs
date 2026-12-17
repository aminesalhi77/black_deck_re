using BlackDeck.Config;
using UnityEngine;
using UnityEngine.Localization.Tables;

namespace BlackDeck.Features;

public class LocalizationBootstrap : MonoBehaviour
{
	[SerializeField]
	private TableReference _localizationTable;

	[SerializeField]
	private LocalizationSheet _builtInLocalizationSheet;

	private ILocalization? _localization;

	private void Awake()
	{
	}

	private ILocalization CreateLocalization()
	{
		return null;
	}

	public ILocalization GetLocalization()
	{
		return null;
	}
}
