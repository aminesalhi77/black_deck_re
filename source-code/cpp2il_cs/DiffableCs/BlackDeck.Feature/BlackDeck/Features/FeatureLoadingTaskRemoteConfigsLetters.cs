namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public sealed class FeatureLoadingTaskRemoteConfigsLetters : FeatureLoadingTask
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<MailLetterConfig, Boolean> <>9__3_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<MailLetterConfig, Boolean> <>9__3_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <CheckSayKitMailConfigLoading>b__3_0(MailLetterConfig l) { }

		[NullableContext(0)]
		internal bool <CheckSayKitMailConfigLoading>b__3_1(MailLetterConfig l) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		[Nullable(0)]
		public GameObject letterPopUpGameObject; //Field offset: 0x10

		public <>c__DisplayClass3_0() { }

		internal bool <CheckSayKitMailConfigLoading>b__2() { }

	}

	[CompilerGenerated]
	private struct <CheckSayKitMailConfigLoading>d__3 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureLoadingTaskRemoteConfigsLetters <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Execute>d__2 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureLoadingTaskRemoteConfigsLetters <>4__this; //Field offset: 0x18
		public CancellationToken cancellationToken; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}


	public FeatureLoadingTaskRemoteConfigsLetters() { }

	protected virtual bool CanExecute(FeatureLoading loading) { }

	[AsyncStateMachine(typeof(<CheckSayKitMailConfigLoading>d__3))]
	private UniTask CheckSayKitMailConfigLoading(CancellationToken token) { }

	private DataModelLetter CreateSayKitDataModelLetter() { }

	[AsyncStateMachine(typeof(<Execute>d__2))]
	protected virtual UniTask Execute(FeatureLoading loading, CancellationToken cancellationToken) { }

	private LetterPopUp ShowLetter(IDataModelLetter letter) { }

}

