namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class LoadingScroll : EffectScroll
{
	[CompilerGenerated]
	private struct <SetupAsync>d__27 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x10
		[Nullable(0)]
		public LoadingScroll <>4__this; //Field offset: 0x18
		private Awaiter <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[SerializeField]
	private float loadingDelta; //Field offset: 0x144
	[CompilerGenerated]
	private Action OnLoadingPrev; //Field offset: 0x148
	[CompilerGenerated]
	private Action OnLoadingNext; //Field offset: 0x150
	private bool _isReady; //Field offset: 0x158
	private bool _isWait; //Field offset: 0x159
	[CompilerGenerated]
	private bool <IsWaitLoadingPrev>k__BackingField; //Field offset: 0x15A
	[CompilerGenerated]
	private bool <IsWaitLoadingNext>k__BackingField; //Field offset: 0x15B
	[CompilerGenerated]
	private bool <DirtyLoadingPrev>k__BackingField; //Field offset: 0x15C
	[CompilerGenerated]
	private bool <DirtyLoadingNext>k__BackingField; //Field offset: 0x15D

	public event Action OnLoadingNext
	{
		[CompilerGenerated]
		 add { } //Length: 160
		[CompilerGenerated]
		 remove { } //Length: 160
	}

	public event Action OnLoadingPrev
	{
		[CompilerGenerated]
		 add { } //Length: 160
		[CompilerGenerated]
		 remove { } //Length: 160
	}

	public private bool DirtyLoadingNext
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public private bool DirtyLoadingPrev
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public private bool IsWaitLoadingNext
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public private bool IsWaitLoadingPrev
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public LoadingScroll() { }

	[CompilerGenerated]
	public void add_OnLoadingNext(Action value) { }

	[CompilerGenerated]
	public void add_OnLoadingPrev(Action value) { }

	private void CheckLastElement(float size, float normalizedPosition, int index) { }

	[CompilerGenerated]
	private bool get_DirtyLoadingNext() { }

	[CompilerGenerated]
	private bool get_DirtyLoadingPrev() { }

	[CompilerGenerated]
	private bool get_IsWaitLoadingNext() { }

	[CompilerGenerated]
	private bool get_IsWaitLoadingPrev() { }

	protected virtual void LateUpdate() { }

	[CompilerGenerated]
	public void remove_OnLoadingNext(Action value) { }

	[CompilerGenerated]
	public void remove_OnLoadingPrev(Action value) { }

	public void ResetElement() { }

	[CompilerGenerated]
	public void set_DirtyLoadingNext(bool value) { }

	[CompilerGenerated]
	public void set_DirtyLoadingPrev(bool value) { }

	[CompilerGenerated]
	public void set_IsWaitLoadingNext(bool value) { }

	[CompilerGenerated]
	public void set_IsWaitLoadingPrev(bool value) { }

	public void Setup() { }

	[AsyncStateMachine(typeof(<SetupAsync>d__27))]
	private UniTaskVoid SetupAsync(CancellationToken token) { }

}

