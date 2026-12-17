namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class ConfirmGuildNamePopUp : BaseWindowWithData<ConfirmGuildNameWindowData>, IGuildWindow
{
	[CompilerGenerated]
	private struct <SaveNameAsync>d__17 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public ConfirmGuildNamePopUp <>4__this; //Field offset: 0x10
		public CancellationToken token; //Field offset: 0x18
		[Nullable(0)]
		private string <validatedName>5__2; //Field offset: 0x20
		[Nullable(0)]
		private Awaiter<Boolean> <>u__1; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestChangeGuildName> <>u__2; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const string CONFIRM_FORMAT = "{0} <sprite name=Gem> {1}"; //Field offset: 0x0
	[SerializeField]
	[Space]
	private TMP_Text confirmButtonText; //Field offset: 0x120
	[SerializeField]
	private TopPanel topPanel; //Field offset: 0x128
	[SerializeField]
	[Space]
	private InputPanel nameInputPanel; //Field offset: 0x130
	[SerializeField]
	private TMP_Text nameMinCharactersText; //Field offset: 0x138
	[SerializeField]
	private GameObject nameCharactersLeftState; //Field offset: 0x140
	[SerializeField]
	private GameObject confirmButtonActiveState; //Field offset: 0x148
	[SerializeField]
	private GameObject confirmButtonDisabledState; //Field offset: 0x150
	private IFeatureGuilds _featureGuilds; //Field offset: 0x158

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public ConfirmGuildNamePopUp() { }

	public virtual WindowType get_WindowType() { }

	public virtual void OnBack() { }

	public void OnCancelClicked() { }

	public void OnConfirmClicked() { }

	public virtual void OnCreate() { }

	private char OnGuildNameValidate(string input, int charIndex, char addedChar) { }

	private void OnNameInputChanged() { }

	protected virtual void OnOpen() { }

	protected virtual void ResetWindow() { }

	[AsyncStateMachine(typeof(<SaveNameAsync>d__17))]
	private UniTaskVoid SaveNameAsync(CancellationToken token) { }

}

