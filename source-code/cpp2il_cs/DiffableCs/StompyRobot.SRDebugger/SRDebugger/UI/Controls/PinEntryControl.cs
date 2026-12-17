namespace SRDebugger.UI.Controls;

[Nullable(0)]
[NullableContext(1)]
public class PinEntryControl : SRMonoBehaviourEx
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass14_0
	{
		public int number; //Field offset: 0x10
		[Nullable(0)]
		public PinEntryControl <>4__this; //Field offset: 0x18

		public <>c__DisplayClass14_0() { }

		internal void <Awake>b__0() { }

	}

	private bool _isVisible; //Field offset: 0x30
	private List<Int32> _numbers; //Field offset: 0x38
	[RequiredField]
	public Image Background; //Field offset: 0x40
	public bool CanCancel; //Field offset: 0x48
	[RequiredField]
	public Button CancelButton; //Field offset: 0x50
	[RequiredField]
	public Text CancelButtonText; //Field offset: 0x58
	[RequiredField]
	public CanvasGroup CanvasGroup; //Field offset: 0x60
	[RequiredField]
	public Animator DotAnimator; //Field offset: 0x68
	public Button[] NumberButtons; //Field offset: 0x70
	public Toggle[] NumberDots; //Field offset: 0x78
	[RequiredField]
	public Text PromptText; //Field offset: 0x80
	[CompilerGenerated]
	private PinEntryControlCallback Complete; //Field offset: 0x88

	public event PinEntryControlCallback Complete
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public PinEntryControl() { }

	[CompilerGenerated]
	public void add_Complete(PinEntryControlCallback value) { }

	protected virtual void Awake() { }

	private void CancelButtonPressed() { }

	public void Clear() { }

	private void HandleCharacter(char i) { }

	public void Hide() { }

	protected void OnCancel() { }

	protected void OnComplete() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	public void PlayInvalidCodeAnimation() { }

	public void PushNumber(int number) { }

	private void RefreshState() { }

	[CompilerGenerated]
	public void remove_Complete(PinEntryControlCallback value) { }

	public void Show() { }

	protected virtual void Update() { }

}

