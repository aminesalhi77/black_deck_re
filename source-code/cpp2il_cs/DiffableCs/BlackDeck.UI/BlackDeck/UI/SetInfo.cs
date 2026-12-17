namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class SetInfo : PoolElement
{
	[SerializeField]
	private DownloadImage iconImage; //Field offset: 0x50
	[SerializeField]
	private TMP_Text nameText; //Field offset: 0x58
	[SerializeField]
	private TMP_Text descriptionText; //Field offset: 0x60
	[SerializeField]
	private CanvasGroup lineState; //Field offset: 0x68
	[SerializeField]
	private string descriptionFormatKey; //Field offset: 0x70

	public TMP_Text DescriptionText
	{
		 get { } //Length: 8
	}

	public SetInfo() { }

	public TMP_Text get_DescriptionText() { }

	public virtual void ResetElement() { }

	public void SetLineState(bool on) { }

	public void Setup(IConfigSetEquipment configSetEquipment) { }

}

