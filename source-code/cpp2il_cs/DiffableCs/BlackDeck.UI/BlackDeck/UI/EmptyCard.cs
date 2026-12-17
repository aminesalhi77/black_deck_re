namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class EmptyCard : BaseElement
{
	[SerializeField]
	private CanvasGroup normalState; //Field offset: 0x30
	[SerializeField]
	private CanvasGroup lockState; //Field offset: 0x38
	[SerializeField]
	private CanvasGroup centerMiddleStarState; //Field offset: 0x40
	[SerializeField]
	private CanvasGroup leftTopStarState; //Field offset: 0x48
	[SerializeField]
	private CanvasGroup rightTopStarState; //Field offset: 0x50
	[SerializeField]
	private CanvasGroup rightBottomStarState; //Field offset: 0x58
	[SerializeField]
	private CanvasGroup leftBottomStarState; //Field offset: 0x60
	private bool _isNormalState; //Field offset: 0x68
	private bool _isLockState; //Field offset: 0x69
	private bool _isStarState; //Field offset: 0x6A
	private int _starCount; //Field offset: 0x6C

	public EmptyCard() { }

	public virtual void ResetElement() { }

	public void SetLockState() { }

	public void SetNormalState() { }

	public void SetStarState(int starCount) { }

	private void UpdateState() { }

}

