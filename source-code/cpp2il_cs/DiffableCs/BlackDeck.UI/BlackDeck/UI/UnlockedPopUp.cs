namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class UnlockedPopUp : BaseWindow
{
	[SerializeField]
	private GameObject nextButtonState; //Field offset: 0x118
	[SerializeField]
	private GameObject goButtonState; //Field offset: 0x120
	[SerializeField]
	private GameObject backButtonState; //Field offset: 0x128
	[SerializeField]
	protected HorizontalScrollSnap scrollSnap; //Field offset: 0x130
	protected IFeatureUnlock FeatureUnlock; //Field offset: 0x138
	private int _previousPage; //Field offset: 0x140
	private bool _isOpen; //Field offset: 0x144

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public UnlockedPopUp() { }

	public virtual WindowType get_WindowType() { }

	public virtual void Hide(bool animated = true) { }

	public void OnBackPageTap() { }

	public virtual void OnCreate() { }

	public void OnNextPageTap() { }

	protected virtual void OnOpen() { }

	public override void OnPageChanged() { }

	protected virtual void ResetWindow() { }

}

