namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class SetContent : PoolElement
{
	[SerializeField]
	private CanvasGroup canvasGroup; //Field offset: 0x50
	[SerializeField]
	private TMP_Text descriptionText; //Field offset: 0x58
	[SerializeField]
	private GridLayoutGroup gridLayoutGroup; //Field offset: 0x60
	[SerializeField]
	private float otherSize; //Field offset: 0x68
	private readonly List<IDataModelEquipment> _slots; //Field offset: 0x70
	private bool _isVisible; //Field offset: 0x78

	public SetContent() { }

	public void AddEquipment(IDataModelEquipment dataEquipment) { }

	public virtual void ResetElement() { }

	public void Setup(IConfigSetEquipment configSetEquipment) { }

	public void SetVisible(bool isVisible) { }

	public void UpdateSize() { }

}

