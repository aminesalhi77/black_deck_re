namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class MailWindow : BaseWindow, ITopPanelWindow
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IDataModelLetter, Boolean> <>9__25_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<IDataModelLetter, Boolean> <>9__25_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <UpdateButtons>b__25_0(IDataModelLetter l) { }

		[NullableContext(0)]
		internal bool <UpdateButtons>b__25_1(IDataModelLetter l) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass23_0
	{
		[Nullable(0)]
		public IDataModelLetter dataLetter; //Field offset: 0x10

		public <>c__DisplayClass23_0() { }

		[NullableContext(0)]
		internal bool <OpenLetter>b__0(LetterPanel p) { }

	}

	[CompilerGenerated]
	private struct <OnClaimAllTapAsync>d__19 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public MailWindow <>4__this; //Field offset: 0x10
		public CancellationToken token; //Field offset: 0x18
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		private Awaiter<IReadOnlyList<IDataModelItem>> <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[SerializeField]
	private TopPanel topPanel; //Field offset: 0x118
	[SerializeField]
	private Transform lettersRoot; //Field offset: 0x120
	[SerializeField]
	private SwapStateButton claimAllButton; //Field offset: 0x128
	[SerializeField]
	private SwapStateButton deleteAllButton; //Field offset: 0x130
	[SerializeField]
	private GameObject emptyState; //Field offset: 0x138
	private IFeatureMail _featureMail; //Field offset: 0x140
	private IFeatureApplication _featureApplication; //Field offset: 0x148
	private IFeatureLiveOps _featureLiveOps; //Field offset: 0x150
	private IReadOnlyList<IDataModelLetter> _letters; //Field offset: 0x158
	private readonly List<LetterPanel> _panels; //Field offset: 0x160

	public override ITopPanel TopPanel
	{
		 get { } //Length: 8
	}

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public MailWindow() { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <OnClaimAllTapAsync>b__19_0(IDataModelLetter l) { }

	protected virtual void AfterClose() { }

	public override ITopPanel get_TopPanel() { }

	public virtual WindowType get_WindowType() { }

	public void OnClaimAllTap() { }

	[AsyncStateMachine(typeof(<OnClaimAllTapAsync>d__19))]
	private UniTaskVoid OnClaimAllTapAsync(CancellationToken token) { }

	public virtual void OnCreate() { }

	public void OnDeleteAllTap() { }

	public void OnDiscordTap() { }

	private void OnLetterChanged(IDataModelLetter dataLetter) { }

	protected virtual void OnOpen() { }

	public void OpenLetter(IDataModelLetter dataLetter) { }

	protected virtual void ResetWindow() { }

	private void UpdateButtons() { }

	private void UpdateLetters() { }

}

