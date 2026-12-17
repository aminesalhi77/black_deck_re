namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class BossWindow : AnimationBaseWindow<WindowData>
{
	[Header("Unique")]
	[SerializeField]
	private CanvasGroup mainCanvasGroup; //Field offset: 0x130
	[SerializeField]
	private CanvasGroup lightCanvasGroup; //Field offset: 0x138
	[SerializeField]
	private CanvasGroup iconCanvasGroup; //Field offset: 0x140
	[SerializeField]
	private CanvasGroup textCanvasGroup; //Field offset: 0x148
	private bool _isClose; //Field offset: 0x150

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public BossWindow() { }

	[CompilerGenerated]
	private void <Close>b__12_0() { }

	private void Action1() { }

	private void Action2() { }

	private void Action3() { }

	public void Close() { }

	public virtual WindowType get_WindowType() { }

	protected virtual void PlayAnimation() { }

	protected virtual void ResetWindow() { }

}

