using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "LocalizationSheet", menuName = "ScriptableObject/Localization/LocalizationSheet", order = 0)]
public class LocalizationSheet : ScriptableObject, ILocalizationSheet
{
	[SerializeField]
	private bool isBuiltIn;

	[Space]
	[SerializeField]
	private List<LocalizationData> localizationData;

	public IReadOnlyList<ILocalizationData> LocalizationData => null;

	public bool IsBuiltIn => false;
}
