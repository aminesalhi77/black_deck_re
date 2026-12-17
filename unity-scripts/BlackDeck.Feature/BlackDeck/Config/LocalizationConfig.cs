using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "LocalizationConfig", menuName = "ScriptableObject/Localization/LocalizationConfig", order = 0)]
public class LocalizationConfig : ScriptableObject
{
	[SerializeField]
	private DataSheet sheet;

	[SerializeField]
	private List<DataSheet> dataSheets;

	public string LocalizationTableId => null;

	public string LocalizationContentsSheetID => null;

	public IReadOnlyList<IDataSheet> DataSheets => null;
}
