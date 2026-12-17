using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class DropStat : BaseElement
{
	[SerializeField]
	private GameObject selfGameObject;

	[SerializeField]
	private CanvasGroup canvasGroup;

	[SerializeField]
	private GameObject backgroundState;

	[SerializeField]
	private TMP_Text statNameText;

	[SerializeField]
	private TMP_Text valueText;

	[SerializeField]
	private TMP_Text maxValueText;

	private IFeatureLevelUpEquipment _featureLevelUpEquipment;

	public void Setup(IDataModelEquipment equipment, IDataModelEquipmentAttribute attribute, bool isDisable, bool isBackground)
	{
	}
}
