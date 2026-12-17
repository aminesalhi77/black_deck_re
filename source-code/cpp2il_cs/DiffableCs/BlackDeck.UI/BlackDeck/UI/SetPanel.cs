namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class SetPanel : BaseElement
{
	[SerializeField]
	private TMP_Text nameText; //Field offset: 0x30
	[SerializeField]
	private DownloadImage icon; //Field offset: 0x38

	public SetPanel() { }

	public void Setup(IConfigSetEquipment configSetEquipment, bool isShowCount = false) { }

}

