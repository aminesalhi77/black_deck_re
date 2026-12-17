namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class LiveOpsRuleItemUI : PoolElement
{
	[SerializeField]
	private TMP_Text titleText; //Field offset: 0x50
	[SerializeField]
	private Image iconImage; //Field offset: 0x58
	[SerializeField]
	private DownloadImage iconDownloadImage; //Field offset: 0x60
	[SerializeField]
	private TMP_Text eventPointsText; //Field offset: 0x68
	[SerializeField]
	[Space]
	private Image backImage; //Field offset: 0x70
	[SerializeField]
	private Image titleBackImage; //Field offset: 0x78
	[SerializeField]
	[Space]
	private LayoutElement layoutElement; //Field offset: 0x80
	[SerializeField]
	private LayoutElement iconLayoutElement; //Field offset: 0x88

	public LiveOpsRuleItemUI() { }

	public void DisableIconSprite() { }

	public virtual void ResetElement() { }

	public void SetBacksColor(Color backColor, Color titleBackColor) { }

	public void SetIconLayoutPreferredWidth(float preferredWidth) { }

	public void SetIconSprite(string iconSprite) { }

	public void SetLayoutParams(float width, float height) { }

	public void SetPointsText(string pointsText) { }

	public void SetTitleText(string titleText) { }

}

