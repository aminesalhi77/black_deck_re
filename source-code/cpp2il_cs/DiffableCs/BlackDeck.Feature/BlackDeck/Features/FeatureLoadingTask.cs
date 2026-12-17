namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public abstract class FeatureLoadingTask : ILoadingTask
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass31_0
	{
		[Nullable(0)]
		public FeatureLoadingTask <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public FeatureLoading loading; //Field offset: 0x18

		public <>c__DisplayClass31_0() { }

		internal bool <TryExecute>b__0() { }

	}

	[CompilerGenerated]
	private struct <TryExecute>d__31 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureLoadingTask <>4__this; //Field offset: 0x18
		[Nullable(0)]
		public FeatureLoading loading; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		[Nullable(0)]
		private <>c__DisplayClass31_0 <>8__1; //Field offset: 0x30
		private float <time>5__2; //Field offset: 0x38
		private Awaiter <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[Nullable(2)]
	private static readonly ILogger Logger; //Field offset: 0x0
	[CompilerGenerated]
	private readonly string <Id>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private float <TimeStart>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private bool <Executed>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private bool <Complete>k__BackingField; //Field offset: 0x1D
	[CompilerGenerated]
	[Nullable(2)]
	private Exception <Exception>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private float <DurationWait>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private float <DurationExecute>k__BackingField; //Field offset: 0x2C

	[PublicAPI]
	public private override bool Complete
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	[PublicAPI]
	public private override float DurationExecute
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[PublicAPI]
	public private override float DurationWait
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[Nullable(2)]
	[PublicAPI]
	public private override Exception Exception
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		private set { } //Length: 8
	}

	[PublicAPI]
	public private override bool Executed
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	[PublicAPI]
	public override string Id
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[PublicAPI]
	public private override float TimeStart
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	private static FeatureLoadingTask() { }

	protected FeatureLoadingTask(string id) { }

	protected override bool CanExecute(FeatureLoading loading) { }

	protected override UniTask Execute(FeatureLoading loading, CancellationToken cancellationToken) { }

	[CompilerGenerated]
	public override bool get_Complete() { }

	[CompilerGenerated]
	public override float get_DurationExecute() { }

	[CompilerGenerated]
	public override float get_DurationWait() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override Exception get_Exception() { }

	[CompilerGenerated]
	public override bool get_Executed() { }

	[CompilerGenerated]
	public override string get_Id() { }

	[CompilerGenerated]
	public override float get_TimeStart() { }

	[CompilerGenerated]
	private void set_Complete(bool value) { }

	[CompilerGenerated]
	private void set_DurationExecute(float value) { }

	[CompilerGenerated]
	private void set_DurationWait(float value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	private void set_Exception(Exception value) { }

	[CompilerGenerated]
	private void set_Executed(bool value) { }

	[CompilerGenerated]
	private void set_TimeStart(float value) { }

	[AsyncStateMachine(typeof(<TryExecute>d__31))]
	[PublicAPI]
	public UniTask TryExecute(FeatureLoading loading, CancellationToken cancellationToken) { }

}

