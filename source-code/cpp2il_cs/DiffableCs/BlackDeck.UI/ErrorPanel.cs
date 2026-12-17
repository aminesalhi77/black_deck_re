//Type is in global namespace

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class ErrorPanel : BaseWindowWithData<ErrorPanelWindowData>
{
	[SerializeField]
	private CanvasGroup errorPanel; //Field offset: 0x120
	[SerializeField]
	private RectTransform errorPanelRect; //Field offset: 0x128
	[SerializeField]
	private TextMeshProUGUI errorPanelText; //Field offset: 0x130
	private Action _closeErrorAction; //Field offset: 0x138
	private Tween _fadeErrorTween; //Field offset: 0x140
	private bool _isErrorPanelClosed; //Field offset: 0x148

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public ErrorPanel() { }

	[CompilerGenerated]
	private void <OnOpen>g__Action|8_0() { }

	protected virtual void AfterClose() { }

	public virtual WindowType get_WindowType() { }

	public virtual void OnBack() { }

	public void OnButtonClick() { }

	protected virtual void OnOpen() { }

}

