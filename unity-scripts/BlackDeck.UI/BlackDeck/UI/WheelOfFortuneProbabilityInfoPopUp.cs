using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class WheelOfFortuneProbabilityInfoPopUp : BaseWindowWithData<WheelOfFortunePopUpData>
{
	[SerializeField]
	private TMP_Text title;

	[SerializeField]
	private TMP_Text description;

	[Space]
	[SerializeField]
	private TMP_Text goldTableName;

	[SerializeField]
	private TMP_Text goldTableItemName;

	[SerializeField]
	private TMP_Text goldTableQuantityName;

	[SerializeField]
	private TMP_Text goldTableProbabilityName;

	[SerializeField]
	private WheelOfFortuneProbabilityRow[] goldTable;

	[Space]
	[SerializeField]
	private TMP_Text silverTableName;

	[SerializeField]
	private TMP_Text silverTableItemName;

	[SerializeField]
	private TMP_Text silverTableQuantityName;

	[SerializeField]
	private TMP_Text silverTableProbabilityName;

	[SerializeField]
	private WheelOfFortuneProbabilityRow[] silverTable;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	protected override void OnOpen()
	{
	}

	private void SetTable(WheelOfFortuneProbabilityRow[] rows, IReadOnlyList<IConfigWheelOfFortuneItem> data)
	{
	}
}
