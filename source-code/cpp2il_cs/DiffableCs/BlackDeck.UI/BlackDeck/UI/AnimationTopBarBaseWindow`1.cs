namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class AnimationTopBarBaseWindow : BaseWindowWithData<T>, ITopPanelWindow
{
	[SerializeField]
	[Space]
	protected TopPanel topPanel; //Field offset: 0x0
	[SerializeField]
	protected RectTransform topPanelRect; //Field offset: 0x0
	private Tween _scaleTween; //Field offset: 0x0
	private bool _isVisibleTopPanel; //Field offset: 0x0

	public override ITopPanel TopPanel
	{
		 get { } //Length: 24
	}

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public AnimationTopBarBaseWindow`1() { }

	protected virtual void AnimationHide(bool animated = true) { }

	protected virtual void AnimationShow(bool animated = true) { }

	public override ITopPanel get_TopPanel() { }

	public virtual WindowType get_WindowType() { }

	protected virtual void ResetWindow() { }

}

