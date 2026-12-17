namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class EquipmentLootItem : PoolElement
{
	[SerializeField]
	private DownloadImage icon; //Field offset: 0x50
	[SerializeField]
	private Image border; //Field offset: 0x58
	[SerializeField]
	private Image background; //Field offset: 0x60
	[SerializeField]
	private RectTransform customIconRect; //Field offset: 0x68
	private IDataModelEquipment _equipment; //Field offset: 0x70

	public EquipmentLootItem() { }

	public void OnButtonClick() { }

	public virtual void ResetElement() { }

	public void Setup(IDataModelEquipment equipment) { }

}

