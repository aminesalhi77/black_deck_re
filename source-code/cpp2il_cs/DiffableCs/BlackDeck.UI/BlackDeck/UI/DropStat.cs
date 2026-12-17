namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class DropStat : BaseElement
{
	[SerializeField]
	private GameObject selfGameObject; //Field offset: 0x30
	[SerializeField]
	private CanvasGroup canvasGroup; //Field offset: 0x38
	[SerializeField]
	private GameObject backgroundState; //Field offset: 0x40
	[SerializeField]
	private TMP_Text statNameText; //Field offset: 0x48
	[SerializeField]
	private TMP_Text valueText; //Field offset: 0x50
	[SerializeField]
	private TMP_Text maxValueText; //Field offset: 0x58
	private IFeatureLevelUpEquipment _featureLevelUpEquipment; //Field offset: 0x60

	public DropStat() { }

	public void Setup(IDataModelEquipment equipment, IDataModelEquipmentAttribute attribute, bool isDisable, bool isBackground) { }

}

