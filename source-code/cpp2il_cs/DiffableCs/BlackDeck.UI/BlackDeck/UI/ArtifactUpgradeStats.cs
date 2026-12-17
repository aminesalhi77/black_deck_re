namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class ArtifactUpgradeStats : BaseElement
{
	[SerializeField]
	private TMP_Text titleText; //Field offset: 0x30
	[SerializeField]
	private StatPanel[] stats; //Field offset: 0x38
	private IFeatureLevelUpEquipment _featureLevelUpEquipment; //Field offset: 0x40
	private IDataModelEquipment _dataEquipment; //Field offset: 0x48
	private IDataModelEquipment _comparisonEquipment; //Field offset: 0x50

	public ArtifactUpgradeStats() { }

	public virtual void OnCreate() { }

	private void SetAttribute(StatPanel panel, IDataModelEquipmentAttribute attribute, IDataModelEquipmentAttribute comparisonAttribute) { }

	public void Setup(IDataModelEquipment dataEquipment, int toLevel) { }

	private void UpdateAttributes() { }

}

