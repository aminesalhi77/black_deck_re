namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class DropInfoPopUp : DropInfoTextPopUp
{
	[SerializeField]
	[Space]
	private TMP_Text ranksText; //Field offset: 0x1C8
	[SerializeField]
	private DownloadImage setIcon; //Field offset: 0x1D0
	[SerializeField]
	private TMP_Text setNameText; //Field offset: 0x1D8
	[SerializeField]
	private Transform itemsRoot; //Field offset: 0x1E0
	[SerializeField]
	private string ranksFormatString; //Field offset: 0x1E8
	[SerializeField]
	private float normalWidth; //Field offset: 0x1F0
	[SerializeField]
	private float minimumWidth; //Field offset: 0x1F4
	private IFeaturePreBattleWindows _featurePreBattleWindows; //Field offset: 0x1F8
	private readonly List<DropItem> _items; //Field offset: 0x200

	public DropInfoPopUp() { }

	protected virtual void ResetWindow() { }

	public void Setup(List<IDataModelEquipment> equipments, int id, RectTransform rect) { }

	public void Setup(List<IDataModelEquipment> equipments, string title, EquipmentSlot slot, RectTransform rect) { }

}

