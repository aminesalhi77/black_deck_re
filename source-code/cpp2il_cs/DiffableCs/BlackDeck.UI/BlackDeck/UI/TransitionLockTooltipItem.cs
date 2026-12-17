namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TransitionLockTooltipItem : TransitionTooltipItem
{
	[Header("Lock Tooltip Item Components")]
	[SerializeField]
	private RectTransform buttonRect; //Field offset: 0x78
	[SerializeField]
	private TMP_Text lockText; //Field offset: 0x80

	public RectTransform ButtonRect
	{
		 get { } //Length: 8
	}

	public TransitionLockTooltipItem() { }

	public RectTransform get_ButtonRect() { }

	public virtual void ResetElement() { }

	public void SetupButtonText(string text) { }

}

