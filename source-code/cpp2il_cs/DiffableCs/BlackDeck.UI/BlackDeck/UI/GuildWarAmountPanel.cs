namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildWarAmountPanel : BaseElement
{
	[SerializeField]
	private Image icon; //Field offset: 0x30
	[SerializeField]
	private TMP_Text text; //Field offset: 0x38
	[SerializeField]
	[Space]
	private string infoLocalizeKeyLabel; //Field offset: 0x40
	[SerializeField]
	private string infoLocalizeKeyBody; //Field offset: 0x48

	public Sprite Icon
	{
		 set { } //Length: 28
	}

	public bool IsActive
	{
		 set { } //Length: 40
	}

	public string Text
	{
		 set { } //Length: 36
	}

	public GuildWarAmountPanel() { }

	public void PanelTap() { }

	public void set_Icon(Sprite value) { }

	public void set_IsActive(bool value) { }

	public void set_Text(string value) { }

}

