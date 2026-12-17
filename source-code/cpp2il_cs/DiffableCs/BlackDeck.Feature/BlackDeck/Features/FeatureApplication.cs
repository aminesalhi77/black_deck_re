namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class FeatureApplication : FeatureBase, IFeatureApplication, IFeature, IFeatureOnApplicationPause2, IFeatureOnApplicationResume
{
	[CompilerGenerated]
	private struct <ChangeServerAsync>d__46 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureApplication <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		private BackendType <newBackendType>5__2; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnApplicationResume>d__54 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureApplication <>4__this; //Field offset: 0x18

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <TryShowRateUs>d__36 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		private CancellationToken <token>5__2; //Field offset: 0x18
		[Nullable(0)]
		private ReviewManager <reviewManager>5__3; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private PlayAsyncOperation<PlayReviewInfo, ReviewErrorCode> <requestFlowOperation>5__4; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestSetRateUsStatus> <>u__2; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	public static string BuildHash; //Field offset: 0x0
	[CompilerGenerated]
	private Action OnReady; //Field offset: 0x10
	[CompilerGenerated]
	private Action OnFocus; //Field offset: 0x18
	[CompilerGenerated]
	private Action OnIsBetaAvailableChanged; //Field offset: 0x20
	[CompilerGenerated]
	private GameMode <GameMode>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private bool <IsFatalError>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private bool <IsReady>k__BackingField; //Field offset: 0x2D
	[CompilerGenerated]
	private bool <OpenDefeatHelpDialog>k__BackingField; //Field offset: 0x2E
	[CompilerGenerated]
	private bool <IsBetaAvailable>k__BackingField; //Field offset: 0x2F
	private Coroutine _loadingProcess; //Field offset: 0x30

	public override event Action OnFocus
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public override event Action OnIsBetaAvailableChanged
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public override event Action OnReady
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	private override string BlackDeck.IFeatureApplication.BuildHash
	{
		private get { } //Length: 72
	}

	public override GameMode GameMode
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public private override bool IsBetaAvailable
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public private override bool IsFatalError
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public override bool IsPurchasesAvailable
	{
		 get { } //Length: 92
	}

	public private override bool IsReady
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public override bool OpenDefeatHelpDialog
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public FeatureApplication() { }

	[CompilerGenerated]
	public override void add_OnFocus(Action value) { }

	[CompilerGenerated]
	public override void add_OnIsBetaAvailableChanged(Action value) { }

	[CompilerGenerated]
	public override void add_OnReady(Action value) { }

	private override string BlackDeck.IFeatureApplication.get_BuildHash() { }

	public override void ChangeServer() { }

	[AsyncStateMachine(typeof(<ChangeServerAsync>d__46))]
	private UniTask ChangeServerAsync(CancellationToken token) { }

	[CompilerGenerated]
	public override GameMode get_GameMode() { }

	[CompilerGenerated]
	public override bool get_IsBetaAvailable() { }

	[CompilerGenerated]
	public override bool get_IsFatalError() { }

	public override bool get_IsPurchasesAvailable() { }

	[CompilerGenerated]
	public override bool get_IsReady() { }

	[CompilerGenerated]
	public override bool get_OpenDefeatHelpDialog() { }

	public override string GetBuildInfoString() { }

	public override bool IsValidBundles() { }

	public override void LoadingCompleted() { }

	public override void OnApplicationPause() { }

	[AsyncStateMachine(typeof(<OnApplicationResume>d__54))]
	public override UniTask OnApplicationResume() { }

	private void OnDataRequestError(IEventBase eventBase) { }

	public virtual void OnDispose() { }

	private static void OnHashGenerated(HashGeneratorResult result) { }

	public virtual void OnInitialized() { }

	private static void OnInjectionCheatDetected(string reason) { }

	private void OnNetworkEvent(NetworkEventType eventType, IError error) { }

	private static void OnObscuredTypeCheatDetected() { }

	private static void OnSpeedCheatDetected() { }

	private static void OnTimeCheatChecked(CheckResult checkResult, ErrorKind errorKind, string log) { }

	private void OnTutorialStageStart(IFeatureTutorialStage stage) { }

	public override void OpenLink(string link) { }

	public override void Reconnect() { }

	[CompilerGenerated]
	public override void remove_OnFocus(Action value) { }

	[CompilerGenerated]
	public override void remove_OnIsBetaAvailableChanged(Action value) { }

	[CompilerGenerated]
	public override void remove_OnReady(Action value) { }

	public override void SaveStatistics() { }

	[CompilerGenerated]
	public override void set_GameMode(GameMode value) { }

	[CompilerGenerated]
	private void set_IsBetaAvailable(bool value) { }

	[CompilerGenerated]
	private void set_IsFatalError(bool value) { }

	[CompilerGenerated]
	private void set_IsReady(bool value) { }

	[CompilerGenerated]
	public override void set_OpenDefeatHelpDialog(bool value) { }

	public override void SetIsBetaAvailable(bool isBetaAvailable) { }

	[AsyncStateMachine(typeof(<TryShowRateUs>d__36))]
	public override UniTask TryShowRateUs() { }

}

