namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildWarBastionHeaderPanel : BaseElement
{
	[SerializeField]
	private Image slotTypeImage; //Field offset: 0x30
	[SerializeField]
	private Sprite godSlotSprite; //Field offset: 0x38
	[SerializeField]
	private Sprite unitSlotSprite; //Field offset: 0x40
	[SerializeField]
	[Space]
	private TMP_Text infoText; //Field offset: 0x48
	[SerializeField]
	[Space]
	private GameObject scorePanelObject; //Field offset: 0x50
	[SerializeField]
	private RectTransform scorePanelRect; //Field offset: 0x58
	[SerializeField]
	private TMP_Text scoreText; //Field offset: 0x60
	private readonly string BastionInfoLocKey; //Field offset: 0x68

	public GuildWarBastionHeaderPanel() { }

	public void OnScorePanelTap() { }

	public virtual void ResetElement() { }

	public void Setup(bool isGodsSlot, string infoTextString, bool isShowScorePanel, int bastionScore = 0) { }

	private void ShowTotalScoreInfoPopUp(RectTransform rect) { }

}

