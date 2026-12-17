using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class ArtifactUpgradeStats : BaseElement
{
	[SerializeField]
	private TMP_Text titleText;

	[SerializeField]
	private StatPanel[] stats;

	private IFeatureLevelUpEquipment _featureLevelUpEquipment;

	private IDataModelEquipment _dataEquipment;

	private IDataModelEquipment _comparisonEquipment;

	public override void OnCreate()
	{
	}

	public void Setup(IDataModelEquipment dataEquipment, int toLevel)
	{
	}

	private void UpdateAttributes()
	{
	}

	private void SetAttribute(StatPanel panel, IDataModelEquipmentAttribute attribute, IDataModelEquipmentAttribute comparisonAttribute)
	{
	}
}
